# 10. Quality requirements

This section lists the quality goals as a tree and as seven scenarios. Each scenario names the test or
configuration that supports it, and the non-functional requirement it relates to.

**Last updated**: 2026-12-06

## Quality tree

```mermaid
flowchart LR
    q["Quality"]
    q --> c["Correctness"]
    q --> r["Reliability"]
    q --> s["Security and privacy"]
    q --> u["Usability"]
    q --> o["Operability"]
    c --> c1["No overbooking under concurrency"]
    c --> c2["Expiry frees seats on time"]
    r --> r1["Bad input gives 4xx, never 500"]
    r --> r2["Retry-safe confirm and cancel"]
    s --> s1["Cannot act for another student"]
    s --> s2["Abuse limit on writes (optional)"]
    s --> s3["Browser security headers"]
    u --> u1["Countdown shows EXPIRED without reload"]
    u --> u2["Plain messages, no blank page"]
    o --> o1["One command to run"]
    o --> o2["Config from environment variables"]
```

## Quality scenarios

Each scenario lists the test or config that supports it. The tests exist in the repository. This
document does not re-run them. The status of each requirement is in the [RTM](../05-rtm/README.md).

### QS-01 Correctness: concurrent applications for a few seats

| Part | Value |
|------|-------|
| Stimulus | 200 applications arrive at the same time for a class with 10 seats |
| Source | Many students |
| Environment | PostgreSQL, one or two backend processes |
| Response | Exactly 10 holds are created. Others get `409 NO_SEATS_AVAILABLE`. |
| Measure | Count of holds equals the seat count |
| Related requirement | NFR-01 ([RTM](../05-rtm/README.md#non-functional-requirements)) |
| Supported by | `backend/tests/SchoolAdmission.Api.Tests/ConcurrencyTests.cs`. `README.md` says the test fails when the `FOR UPDATE` lock is removed. |

### QS-02 Correctness: an unpaid hold expires

| Part | Value |
|------|-------|
| Stimulus | Time passes the hold's `expiresAt` with no request |
| Source | Clock |
| Environment | Manual test clock |
| Response | The seat is free. A confirm after the expiry returns `409 HOLD_EXPIRED`. The student can apply again. |
| Measure | Exact duration honoured to the millisecond (per `README.md`) |
| Related requirement | FR-06 ([RTM](../05-rtm/README.md#functional-requirements)) |
| Supported by | `backend/tests/SchoolAdmission.Api.Tests/ExpiryTests.cs` |

### QS-03 Reliability: malformed input

| Part | Value |
|------|-------|
| Stimulus | A class name with a NUL character, a `null` name, or other bad input |
| Source | Any client |
| Environment | Running API |
| Response | `400` with a problem body. No `500`. |
| Measure | Status code is 4xx |
| Related requirement | NFR-03 (Partial), NFR-04 ([RTM](../05-rtm/README.md#non-functional-requirements)) |
| Supported by | `backend/tests/SchoolAdmission.Api.Tests/ClassApiTests.cs` (NUL and null cases). `backend/tests/SchoolAdmission.Api.Tests/HoldApiTests.cs` covers unknown and malformed hold IDs. |

### QS-04 Security: abuse limit on writes

| Part | Value |
|------|-------|
| Stimulus | More writes than `RATE_LIMIT_WRITES_PER_MINUTE` from one client IP in a minute |
| Source | One client |
| Environment | Public deployment with the limit set |
| Response | `429 TOO_MANY_REQUESTS`. Reads are not limited. |
| Measure | Status code 429 with code `TOO_MANY_REQUESTS` |
| Related requirement | FR-19 ([RTM](../05-rtm/README.md#functional-requirements)) |
| Supported by | `backend/tests/SchoolAdmission.Api.Tests/HostingTests.cs`. The limit is off by default. |

### QS-05 Security: browser protections

| Part | Value |
|------|-------|
| Stimulus | Any page load |
| Environment | nginx container or Vercel |
| Response | Content-Security-Policy limited to the app's own origin and the backend, `X-Frame-Options: DENY`, `X-Content-Type-Options: nosniff`, `Referrer-Policy: no-referrer` |
| Measure | Headers present on responses |
| Related requirement | NFR-06 ([RTM](../05-rtm/README.md#non-functional-requirements)) |
| Supported by | `frontend/nginx.conf` and `vercel.json`. No automated test. |

### QS-06 Usability: countdown and expiry in the browser

| Part | Value |
|------|-------|
| Stimulus | The countdown reaches zero while the page is open |
| Source | Student |
| Environment | Browser with a device clock that may be wrong |
| Response | The page shows `EXPIRED` and disables the pay button, with no reload. The countdown follows the server clock. |
| Measure | Status changes without a page reload |
| Related requirement | FR-15 ([RTM](../05-rtm/README.md#functional-requirements)) |
| Supported by | `frontend/src/pages/ApplicationPage.test.tsx`, `frontend/src/lib/format.test.ts`. A double-click on pay sends one request (same test file). |

### QS-07 Operability: start with one command

| Part | Value |
|------|-------|
| Stimulus | `docker compose up --build` on a machine with Docker only |
| Environment | Local |
| Response | Database, backend and frontend start. The backend answers GET /health. |
| Measure | The health endpoint returns `200 {"status":"ok"}` when the database is reachable |
| Related requirement | NFR-07 ([RTM](../05-rtm/README.md#non-functional-requirements)) |
| Supported by | `docker-compose.yml` and `backend/src/SchoolAdmission.Api/Program.cs`. No automated test of the health endpoint. |

## Summary of coverage

- Each scenario is backed by either an automated test or a configuration file.
- The health endpoint and the security headers have no automated test.
- Full status per requirement is in the [traceability matrix](../05-rtm/README.md).

**Evidence:** `backend/tests/SchoolAdmission.Api.Tests/ConcurrencyTests.cs`, `backend/tests/SchoolAdmission.Api.Tests/ExpiryTests.cs`,
`backend/tests/SchoolAdmission.Api.Tests/ClassApiTests.cs`, `backend/tests/SchoolAdmission.Api.Tests/HoldApiTests.cs`,
`backend/tests/SchoolAdmission.Api.Tests/HostingTests.cs`, `frontend/nginx.conf`, `vercel.json`,
`frontend/src/pages/ApplicationPage.test.tsx`, `docker-compose.yml`, `README.md`
