---
status: accepted
date: 2026-11-18
decision-makers: project maintainers
---

# Compute hold expiry on read, with a background sweeper for tidying

## Context and Problem Statement

A seat is held for a fixed time (`HOLD_DURATION_SECONDS`, default 600) and must come back
automatically if the fee is not paid. The app can run on Vercel, where idle instances are paused,
so a timer inside one process cannot be relied on. The UI also shows a live countdown.

## Decision Drivers

* No seat may stay blocked after its time is up, even when no background job runs.
* The hosting platform may pause idle instances.
* The countdown must be exact enough for the student to see it count down.

## Considered Options

* Compute expiry on every read, with a background sweeper that only tidies stored rows
* Background job only
* Per-hold timers or an external scheduler (for example a queue with delayed messages)

## Decision Outcome

Chosen option: "Compute expiry on every read, with a background sweeper that only tidies", because
correctness then needs no running process: a hold occupies a seat only while `now < expiresAt`, and
every read and every count compares the stored `expiresAt` with the current server time.

A hold occupies a seat only while `now < expiresAt`. Every read and every count compares the
stored `expiresAt` with the current server time, so an expired hold is treated as `EXPIRED` the
moment its time passes. `HoldExpirySweeper` runs every `HOLD_SWEEP_INTERVAL_SECONDS` (default 5)
and rewrites such rows to `EXPIRED`. It only tidies stored data; correctness does not depend on it.

### Consequences

* Good, because no seat stays blocked after its time is up, even without the sweeper.
* Good, because the clock is read from one place (`TimeProvider`), which makes tests with a manual clock possible.
* Bad, because stored status can lag behind the true status until the sweeper or a request rewrites
  it. Queries must always apply the time check.
* Neutral, because with several processes the clocks must agree. `ASSUMPTIONS.md` assumes they do
  (the same host in compose).
* Neutral, because the UI follows the server clock (from the HTTP `Date` header), which limits
  device clock errors.

### Confirmation

`backend/tests/SchoolAdmission.Api.Tests/ExpiryTests.cs` moves a manual clock past the hold time and
checks that the seat frees without an API call, that a confirm then fails, and that the sweeper
rewrites stale rows. Time is read only through the injected `TimeProvider` in
`backend/src/SchoolAdmission.Api/Services/AdmissionService.cs`.

## Pros and Cons of the Options

### Compute expiry on every read, with a sweeper for tidying (chosen)

* Good, because expiry is exact and needs no running timer.
* Good, because stored rows are still tidied by the sweeper.
* Bad, because every query has to apply the same time check.

### Background job only

* Good, because the stored status is always current.
* Bad, because seats stay held until the next job run, and the job does not run while the platform
  pauses the instance.
* `README.md` states that correctness must not depend on the sweeper, because hosting platforms pause
  idle instances.

### Per-hold timers or an external scheduler

* Good, because timing is exact.
* Bad, because it adds an extra moving part to the stack.
* Not used in the repository, and the read-time check already gives exact results. (inferred)

## More Information

Backfilled on 2026-12-05 from the code and converted to MADR on 2026-12-06. Evidence:
`backend/src/SchoolAdmission.Api/Services/HoldExpirySweeper.cs`,
`backend/src/SchoolAdmission.Api/Domain/AdmissionHold.cs`,
`backend/src/SchoolAdmission.Api/Infrastructure/AdmissionOptions.cs`, `README.md`, `ASSUMPTIONS.md`.
The date is the earliest git evidence: the sweeper file was first added on 2026-11-18. The original
reasoning was not recorded; points marked (inferred) are reconstructed. Related:
[ADR-0002](0002-serialise-seat-booking-with-postgres-row-lock.md).
