# ADR-0002: Serialise seat booking with a PostgreSQL row lock

**Date**: unknown
**Status**: accepted
**Deciders**: repository maintainers
**Backfilled**: yes, reconstructed from the code on 2026-12-05. The original decision date is unknown.

## Context

A class has a fixed number of seats, and seats must never be oversold. Many applications can
arrive at the same moment. The backend can run as more than one process: `docker compose --profile multi`
starts a second backend on the same database, and the Vercel deployment can run several instances.
Any rule that lives only in one process's memory would break across processes.

## Decision

We use PostgreSQL itself as the lock. Creating a hold starts a transaction, runs
`SELECT ... FOR UPDATE` on the class row, then counts the seats that are `HELD` or `CONFIRMED`
and inserts the new hold only if a seat is free. Confirm and cancel lock the hold row the same way.
A partial unique index on `(class_id, student_id)` for active statuses is a second guard.

## Alternatives Considered

### Alternative 1: In-process lock (for example a mutex or semaphore)
- **Pros**: Simple, no database work.
- **Cons**: Only protects one process.
- **Why not**: Two backend processes sharing one database would both see a free seat. The repository tests this case with two app instances that have separate connection pools (`backend/tests/SchoolAdmission.Api.Tests/ConcurrencyTests.cs`).

### Alternative 2: Optimistic concurrency with retries
- **Pros**: No long waits; no row locks held.
- **Cons**: Needs a version column or retry loop, and retries under heavy load are harder to reason about.
- **Why not**: `ASSUMPTIONS.md` states that the row lock is "much simpler than optimistic retries" and is enough for this traffic.

### Alternative 3: Serializable isolation level
- **Pros**: The database detects conflicts for us.
- **Cons**: Serialization failures must be retried by the caller.
- **Why not**: The repository does not discuss this option. Not chosen in code. (inferred)

## Consequences

### Positive
- The rule "held plus confirmed never exceeds total seats" holds across processes.
- Automated tests fail when the lock is removed, so the guarantee is checked.

### Negative
- Applications to the same class run one after another. Different classes do not block each other.
- Lock waits add latency under heavy load on one class.

### Risks
- If lock acquisition times out, the API returns `503 SERVICE_UNAVAILABLE` with a `Retry-After` header. Clients must retry.
- The guarantee depends on every write path taking the lock. A new write path that skips it would break the rule.
