# ADR-0003: Compute hold expiry on read, with a background sweeper for tidying

**Date**: unknown
**Status**: accepted
**Deciders**: repository maintainers
**Backfilled**: yes, reconstructed from the code on 2026-12-05. The original decision date is unknown.

## Context

A seat is held for a fixed time (`HOLD_DURATION_SECONDS`, default 600) and must come back
automatically if the fee is not paid. The app can run on Vercel, where idle instances are paused,
so a timer inside one process cannot be relied on. The UI also shows a live countdown.

## Decision

A hold occupies a seat only while `now < expiresAt`. Every read and every count compares the
stored `expiresAt` with the current server time, so an expired hold is treated as `EXPIRED` the
moment its time passes. `HoldExpirySweeper` runs every `HOLD_SWEEP_INTERVAL_SECONDS` (default 5)
and rewrites such rows to `EXPIRED`. It only tidies stored data; correctness does not depend on it.

## Alternatives Considered

### Alternative 1: Background job only
- **Pros**: Stored status is always current.
- **Cons**: Seats stay held until the next job run. The job does not run while the platform pauses the instance.
- **Why not**: `README.md` states that correctness must not depend on the sweeper, because hosting platforms pause idle instances.

### Alternative 2: Per-hold timers or an external scheduler (for example a queue with delayed messages)
- **Pros**: Exact timing.
- **Cons**: Adds an extra moving part to the stack.
- **Why not**: Not used in the repository. The read-time check already gives exact results. (inferred)

## Consequences

### Positive
- No seat stays blocked after its time is up, even without the sweeper.
- The clock is read from one place (`TimeProvider`), which makes tests with a manual clock possible.

### Negative
- Stored status can lag behind the true status until the sweeper or a request rewrites it. Queries must always apply the time check.

### Risks
- With several processes, the clocks must agree. `ASSUMPTIONS.md` assumes they do (the same host in compose).
- The UI follows the server clock (from the HTTP `Date` header), which limits device clock errors.
