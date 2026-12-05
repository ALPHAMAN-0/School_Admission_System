---
status: accepted
date: 2026-11-18
decision-makers: project maintainers
---

# Serialise seat booking with a PostgreSQL row lock

## Context and Problem Statement

A class has a fixed number of seats, and seats must never be oversold. Many applications can
arrive at the same moment. The backend can run as more than one process: `docker compose --profile multi`
starts a second backend on the same database, and the Vercel deployment can run several instances.
Any rule that lives only in one process's memory would break across processes.

## Decision Drivers

* Held plus confirmed seats must never exceed the seats of a class, even under concurrency.
* The rule must hold when several backend processes share one database.
* The design must stay simple enough for this traffic (`ASSUMPTIONS.md`).

## Considered Options

* PostgreSQL row lock (`SELECT ... FOR UPDATE`) on the class row, with a partial unique index
* In-process lock (for example a mutex or semaphore)
* Optimistic concurrency with retries
* Serializable isolation level

## Decision Outcome

Chosen option: "PostgreSQL row lock on the class row", because PostgreSQL itself serialises the
writers, so the rule holds across processes, and it is much simpler than optimistic retries for
this traffic.

We use PostgreSQL itself as the lock. Creating a hold starts a transaction, runs
`SELECT ... FOR UPDATE` on the class row, then counts the seats that are `HELD` or `CONFIRMED`
and inserts the new hold only if a seat is free. Confirm and cancel lock the hold row the same way.
A partial unique index on `(class_id, student_id)` for active statuses is a second guard.

### Consequences

* Good, because the rule "held plus confirmed never exceeds total seats" holds across processes.
* Good, because automated tests fail when the lock is removed, so the guarantee is checked.
* Bad, because applications to the same class run one after another. Different classes do not block each other.
* Bad, because lock waits add latency under heavy load on one class.
* Bad, because if lock acquisition times out, the API returns `503 SERVICE_UNAVAILABLE` with a
  `Retry-After` header, and clients must retry.
* Neutral, because the guarantee depends on every write path taking the lock. A new write path
  that skips it would break the rule.

### Confirmation

`backend/tests/SchoolAdmission.Api.Tests/ConcurrencyTests.cs` runs many simultaneous applications
and confirms, against a real PostgreSQL server, and includes a case with two app instances that have
separate connection pools. The lock points are in `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs`
(`CreateHoldAsync`, `ConfirmHoldAsync`, `CancelHoldAsync` and `LockHoldAsync`). A reviewer checks
that any new write path takes one of them.

## Pros and Cons of the Options

### PostgreSQL row lock on the class row (chosen)

* Good, because the lock is held by the database, so it works for every backend process.
* Good, because the partial unique index is a second guard in the database itself.
* Bad, because applications to one class are serialised (each takes a few milliseconds).

### In-process lock (for example a mutex or semaphore)

* Good, because it is simple and needs no database work.
* Bad, because it only protects one process: two backend processes sharing one database would both
  see a free seat. The repository tests this case with two app instances (`ConcurrencyTests.cs`).

### Optimistic concurrency with retries

* Good, because there are no long waits and no row locks are held.
* Bad, because it needs a version column or a retry loop, and retries under heavy load are harder to
  reason about. `ASSUMPTIONS.md` calls the row lock "much simpler than optimistic retries".

### Serializable isolation level

* Good, because the database detects conflicts.
* Bad, because serialisation failures must be retried by the caller.
* Not chosen in code, and the repository does not discuss it. (inferred)

## More Information

Backfilled on 2026-12-05 from the code and converted to MADR on 2026-12-06. Evidence:
`backend/src/SchoolAdmission.Api/Services/AdmissionService.cs`,
`backend/src/SchoolAdmission.Api/Data/AdmissionDbContext.cs`,
`backend/tests/SchoolAdmission.Api.Tests/ConcurrencyTests.cs`, `ASSUMPTIONS.md`. The date is the
earliest git evidence: the service file was first added on 2026-11-18. The original reasoning was not
recorded; points marked (inferred) are reconstructed. Related: [ADR-0003](0003-compute-hold-expiry-on-read.md).
