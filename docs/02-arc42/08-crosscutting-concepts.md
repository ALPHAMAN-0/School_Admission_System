# 8. Crosscutting concepts

This section describes the concepts that cut across the parts: identity, validation, errors, logging,
persistence, time, configuration, web protection, background work, the user interface and testing.

**Last updated**: 2026-12-06

## Identity and authorisation

- There is no login. The student is identified by the `X-Student-Id` header, which must be exactly 17 ASCII digits after trimming (`backend/src/SchoolAdmission.Api/Infrastructure/StudentIdentity.cs`). A missing header gives `400 MISSING_STUDENT_ID`. A wrong format gives `400 INVALID_STUDENT_ID`.
- Ownership is the only check. Confirm and cancel return `403 NOT_HOLD_OWNER` when the hold belongs to another student.
- Reading a hold (`GET /holds/{holdId}`) needs no student header.
- The UI accepts Bengali digits and removes spaces and dashes before sending.
- See [ADR-0004](../04-adr/0004-identify-students-by-birth-registration-number.md) and risk R-01 in [11](11-risks-and-technical-debt.md).

## Validation

- Class name: required, collapsed whitespace, 1 to 100 characters, no control characters, no unpaired surrogates, no bidirectional override characters (`backend/src/SchoolAdmission.Api/Domain/SchoolClass.cs`). Zero-width joiners stay allowed for Bangla text.
- Seats: a whole number of at least 1, up to the 32-bit integer limit.
- Validation errors return `400 VALIDATION_FAILED` with a per-field `errors` object.
- Malformed JSON or wrong types return `400 INVALID_REQUEST`.
- Request bodies are limited to 16 KB (`backend/src/SchoolAdmission.Api/Program.cs`).
- Route IDs that cannot be valid are treated as not found (`404`), not as bad input.
- The database also checks values: `total_seats > 0`, name length, the status list and a 17-digit `student_id` pattern (`backend/src/SchoolAdmission.Api/Data/AdmissionDbContext.cs`).

## Error handling

- Expected failures are `ApiError` values (`backend/src/SchoolAdmission.Api/Infrastructure/ApiError.cs`). Each has an HTTP status, a `code`, a title and a detail.
- Every error is an RFC 9457 problem-details response with a `code` extension. A `traceId` is added to all problem responses.
- `ApiExceptionHandler` maps unexpected exceptions (`backend/src/SchoolAdmission.Api/Infrastructure/ApiExceptionHandler.cs`):
  - text the database cannot store: `400 INVALID_REQUEST`
  - unique violation: `409 CONFLICT`
  - busy or unreachable database, lock timeout, deadlock: `503 SERVICE_UNAVAILABLE` with `Retry-After: 2`
  - anything else: `500 INTERNAL_ERROR` with a generic message and no stack trace
- The frontend maps each `code` to a Bengali message. A network failure, a timeout, or a body that is not JSON gets its own plain message (`frontend/src/api/errors.ts`).

Error codes are listed in the API table in `README.md`.

## Logging

- The API Server uses the built-in `ILogger`. Client errors are logged at information level. Server errors are logged as errors with the exception.
- The sweeper logs how many holds it released (information) and logs failures as warnings. It keeps running after a failure.
- Startup logs the database wait attempts (warning) and "Database is up to date" (information).
- EF Core command logs are set to warning in `backend/src/SchoolAdmission.Api/appsettings.json`.
- No structured log sink, metrics or tracing is configured in the repository.

## Persistence

- PostgreSQL, accessed with EF Core 10 and the Npgsql provider. Table names are in snake case (`classes`, `holds`).
- Seat accounting uses explicit row locks (`SELECT ... FOR UPDATE`), and the sweeper uses `FOR UPDATE SKIP LOCKED` ([ADR-0002](../04-adr/0002-serialise-seat-booking-with-postgres-row-lock.md)).
- Indexes: seat counting per class and status, "my applications" per student, expiry of held rows, and a partial unique index on `(class_id, student_id)` for `HELD` and `CONFIRMED`.
- Migrations: `InitialSchema` (file timestamp 2026-11-17) and `AllowDuplicateClassNames` (2026-11-17), both in `backend/src/SchoolAdmission.Api/Data/Migrations/`. The first one is `backend/src/SchoolAdmission.Api/Data/Migrations/20261117180951_InitialSchema.cs`.
- Migrations run at start-up under a PostgreSQL advisory lock. They use the unpooled connection when one is configured, because session locks do not work through a transaction pooler.
- Connection pooling: the `DATABASE_URL` conversion sets a maximum pool size of 20 and short idle lifetimes, and turns off reset on close for pooler hosts (`backend/src/SchoolAdmission.Api/Infrastructure/DatabaseConnection.cs`).
- The domain model is drawn in [C4 Level 4](../03-c4-model/04-code.md).

## Time

- All time comes from an injected `TimeProvider`, so tests can use a manual clock (`backend/tests/SchoolAdmission.Api.Tests/Infrastructure/ManualTimeProvider.cs`).
- Times are returned in UTC. A custom JSON converter is registered for date-time values (`backend/src/SchoolAdmission.Api/Infrastructure/UtcDateTimeOffsetJsonConverter.cs`).
- The frontend keeps the offset between the device clock and the server clock, taken from the HTTP `Date` header, and uses it for the countdown (`frontend/src/lib/clock.ts`).

## Configuration

- Options are read from environment variables and validated at start-up. A bad `HOLD_DURATION_SECONDS` or `HOLD_SWEEP_INTERVAL_SECONDS` stops the app with a clear message (`backend/src/SchoolAdmission.Api/Infrastructure/AdmissionOptions.cs`).
- The frontend reads the backend URL at run time from `window.__APP_CONFIG__`, then at build time, then from a default.

## Security headers and web protection

- The API sends `Cache-Control: no-store` and `X-Content-Type-Options: nosniff` on every response.
- CORS allows any origin by default. The API uses no cookies, so no credentials are sent. `CORS_ALLOWED_ORIGINS` can restrict it. The `Date` header is exposed for the clock.
- The frontend sends a Content-Security-Policy that allows only its own origin and the configured backend for connections. It also sends `X-Frame-Options: DENY` and `Referrer-Policy: no-referrer` (`frontend/nginx.conf`, `vercel.json`).
- Writes can be rate limited per client IP (`RATE_LIMIT_WRITES_PER_MINUTE`). Reads are never limited. A limited request gets `429 TOO_MANY_REQUESTS`. The limit is off by default.

## Background work

- `HoldExpirySweeper` is a hosted service. It runs every `HOLD_SWEEP_INTERVAL_SECONDS` seconds and runs in every process. The row lock with `SKIP LOCKED` lets several processes run it at the same time.
- Correctness never depends on it (see [ADR-0003](../04-adr/0003-compute-hold-expiry-on-read.md)).

## User interface

- The UI is in Bengali. Statuses show Bengali and English (for example the expired status).
- Live data uses polling: 3 seconds for the class list and the application page, 5 seconds for "my applications". A tick is skipped while the previous request is still running. Polling pauses in hidden tabs.
- The student number is kept in `localStorage` under one key. A value changed by hand is ignored unless it is 17 digits. Other open tabs follow the change.
- A hash router keeps the page on refresh and works on any static host (`frontend/src/hooks/useHashRoute.ts`).
- Requests time out after 15 seconds (`frontend/src/api/client.ts`).
- Each page has an error boundary. A broken link shows the class list, not a blank page.

## Testing

- Backend: xUnit integration tests against a real PostgreSQL server. Each test class creates its own database and drops it afterwards (`backend/tests/SchoolAdmission.Api.Tests/Infrastructure/TestDatabase.cs`).
- Frontend: Vitest with jsdom and Testing Library. No backend or browser is needed.
- Details and the tests that prove each rule are in [10 Quality requirements](10-quality-requirements.md) and the [RTM](../05-rtm/README.md).

**Evidence:** `backend/src/SchoolAdmission.Api/Infrastructure/`, `backend/src/SchoolAdmission.Api/Program.cs`,
`backend/src/SchoolAdmission.Api/Domain/SchoolClass.cs`, `backend/src/SchoolAdmission.Api/Data/AdmissionDbContext.cs`,
`backend/src/SchoolAdmission.Api/Services/HoldExpirySweeper.cs`, `frontend/nginx.conf`, `vercel.json`, `frontend/src/api/client.ts`,
`frontend/src/hooks/useStudentId.ts`, `frontend/src/hooks/usePolledQuery.ts`, `frontend/src/lib/clock.ts`
