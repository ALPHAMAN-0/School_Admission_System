# Requirements traceability matrix

**Last updated**: 2026-12-05

## Sources and legend

Requirements come from three places:

- `README.md`: the features, the API table, the error codes and the configuration table.
- `ASSUMPTIONS.md`: the rules chosen where the scope was open (classes, identity, holds, errors, frontend).
- Inferred from code: behaviour visible in the code but not written in a document. Nothing in this
  matrix is inferred without a source file; every row names where it came from.

Status values:

| Status | Meaning |
|--------|---------|
| `Implemented` | The code does what the source says. Static reading shows it. |
| `Partial` | Part of the requirement is in the code or tested. The rest is not. |
| `Not implemented` | Described in a document but missing in the code. |
| `Unverified` | Cannot be decided from static reading. |

Verification is the automated test file that covers the requirement, or `None (no automated test)`.

Design links point to the arc42 section and the ADR that explain the requirement.

## Functional requirements

| ID | Requirement | Source | Design (arc42 / ADR) | Implementation | Verification | Status |
|----|-------------|--------|----------------------|----------------|--------------|--------|
| FR-01 | Create a class with a name and a number of seats | `README.md` (API 1), `ASSUMPTIONS.md` (Classes) | [§5](../architecture/05-building-block-view.md), [ADR-0005](../adr/0005-asp-net-core-minimal-api-with-ef-core-and-postgresql.md) | `backend/src/SchoolAdmission.Api/Endpoints/ClassEndpoints.cs`, `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs` | `backend/tests/SchoolAdmission.Api.Tests/ClassApiTests.cs` | Implemented |
| FR-02 | List all classes with total, held, confirmed and free seats | `README.md` (API 2) | [§6](../architecture/06-runtime-view.md), [ADR-0006](../adr/0006-react-vite-spa-served-by-nginx-with-runtime-config.md) | `backend/src/SchoolAdmission.Api/Endpoints/ClassEndpoints.cs`, `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs`, `frontend/src/pages/ClassListPage.tsx` | `backend/tests/SchoolAdmission.Api.Tests/ClassApiTests.cs`, `frontend/src/pages/ClassListPage.test.tsx` | Implemented |
| FR-03 | Get one class with its seat counts | `README.md` (API 3) | [§5](../architecture/05-building-block-view.md) | `backend/src/SchoolAdmission.Api/Endpoints/ClassEndpoints.cs`, `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs` | `backend/tests/SchoolAdmission.Api.Tests/ClassApiTests.cs` | Implemented |
| FR-04 | Apply for a seat: create a hold for the student, `201` on success, `409` when the class is full | `README.md` (API 4, errors), `ASSUMPTIONS.md` (Holds) | [§6](../architecture/06-runtime-view.md), [ADR-0002](../adr/0002-serialise-seat-booking-with-postgres-row-lock.md) | `backend/src/SchoolAdmission.Api/Endpoints/ClassEndpoints.cs`, `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs` | `backend/tests/SchoolAdmission.Api.Tests/HoldApiTests.cs` | Implemented |
| FR-05 | A student has at most one active application (`HELD` or `CONFIRMED`) per class | `ASSUMPTIONS.md` (Holds), `README.md` (errors `ALREADY_APPLIED`) | [§8](../architecture/08-crosscutting-concepts.md), [ADR-0002](../adr/0002-serialise-seat-booking-with-postgres-row-lock.md) | `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs`, `backend/src/SchoolAdmission.Api/Data/AdmissionDbContext.cs` | `backend/tests/SchoolAdmission.Api.Tests/HoldApiTests.cs` | Implemented |
| FR-06 | A hold expires after `HOLD_DURATION_SECONDS` and the seat is freed without any API call | `README.md` (configuration), `ASSUMPTIONS.md` (Holds, expiry and status) | [§6](../architecture/06-runtime-view.md), [ADR-0003](../adr/0003-compute-hold-expiry-on-read.md) | `backend/src/SchoolAdmission.Api/Domain/AdmissionHold.cs`, `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs`, `backend/src/SchoolAdmission.Api/Services/HoldExpirySweeper.cs`, `backend/src/SchoolAdmission.Api/Infrastructure/AdmissionOptions.cs` | `backend/tests/SchoolAdmission.Api.Tests/ExpiryTests.cs` | Implemented |
| FR-07 | Read the status of one application (`HELD`, `CONFIRMED`, `EXPIRED` or `CANCELLED`) | `README.md` (API 5) | [§5](../architecture/05-building-block-view.md) | `backend/src/SchoolAdmission.Api/Endpoints/HoldEndpoints.cs`, `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs` | `backend/tests/SchoolAdmission.Api.Tests/HoldApiTests.cs` | Implemented |
| FR-08 | Confirm (pay) an active hold before it expires. Only the owner may confirm. Repeating a confirm changes nothing. | `README.md` (API 6), `ASSUMPTIONS.md` (Holds, Confirm) | [§6](../architecture/06-runtime-view.md), [ADR-0002](../adr/0002-serialise-seat-booking-with-postgres-row-lock.md) | `backend/src/SchoolAdmission.Api/Endpoints/HoldEndpoints.cs`, `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs`, `backend/src/SchoolAdmission.Api/Domain/AdmissionHold.cs` | `backend/tests/SchoolAdmission.Api.Tests/HoldApiTests.cs`, `backend/tests/SchoolAdmission.Api.Tests/ExpiryTests.cs` | Implemented |
| FR-09 | Cancel an active application (`DELETE`). Owner only. Repeating it returns `204`. A confirmed admission cannot be cancelled. | `README.md` (API 7), `ASSUMPTIONS.md` (Cancel) | [§6](../architecture/06-runtime-view.md) | `backend/src/SchoolAdmission.Api/Endpoints/HoldEndpoints.cs`, `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs` | `backend/tests/SchoolAdmission.Api.Tests/HoldApiTests.cs`, `backend/tests/SchoolAdmission.Api.Tests/ExpiryTests.cs` | Implemented |
| FR-10 | List all applications of one student, with class names | `README.md` (API 8) | [§5](../architecture/05-building-block-view.md) | `backend/src/SchoolAdmission.Api/Endpoints/HoldEndpoints.cs`, `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs`, `frontend/src/pages/MyApplicationsPage.tsx` | `backend/tests/SchoolAdmission.Api.Tests/HoldApiTests.cs`, `frontend/src/App.test.tsx` | Implemented |
| FR-11 | Identify the student by the 17-digit number in the `X-Student-Id` header. Missing or invalid values return `400`. | `README.md` (API intro, errors), `ASSUMPTIONS.md` (Student identity) | [§8](../architecture/08-crosscutting-concepts.md), [ADR-0004](../adr/0004-identify-students-by-birth-registration-number.md) | `backend/src/SchoolAdmission.Api/Infrastructure/StudentIdentity.cs` | `backend/tests/SchoolAdmission.Api.Tests/HoldApiTests.cs` | Implemented |
| FR-12 | Class names: required, 1 to 100 characters after tidying, no control or bidirectional characters. Zero-width joiners allowed for Bangla. | `ASSUMPTIONS.md` (Classes, Limits) | [§8](../architecture/08-crosscutting-concepts.md) | `backend/src/SchoolAdmission.Api/Domain/SchoolClass.cs`, `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs` | `backend/tests/SchoolAdmission.Api.Tests/ClassApiTests.cs` | Implemented |
| FR-13 | Two classes may have the same name | `ASSUMPTIONS.md` (Classes) | [§9](../architecture/09-architecture-decisions.md) | `backend/src/SchoolAdmission.Api/Data/Migrations/20261117184214_AllowDuplicateClassNames.cs` | `backend/tests/SchoolAdmission.Api.Tests/ClassApiTests.cs` | Implemented |
| FR-14 | The web UI is in Bengali and has four pages: class list, create class, application, my applications | `README.md` (Using the app), `ASSUMPTIONS.md` (Frontend) | [§5](../architecture/05-building-block-view.md) | `frontend/src/App.tsx`, `frontend/src/pages/` | `frontend/src/pages/ClassListPage.test.tsx`, `frontend/src/pages/CreateClassPage.test.tsx`, `frontend/src/pages/ApplicationPage.test.tsx`, `frontend/src/App.test.tsx` | Implemented |
| FR-15 | The application page shows a live countdown that switches to `EXPIRED` without a reload, and follows the server clock | `README.md` (Using the app, tests), `ASSUMPTIONS.md` (Frontend) | [§6](../architecture/06-runtime-view.md), [§8](../architecture/08-crosscutting-concepts.md) | `frontend/src/pages/ApplicationPage.tsx`, `frontend/src/hooks/useNow.ts`, `frontend/src/lib/clock.ts` | `frontend/src/pages/ApplicationPage.test.tsx`, `frontend/src/lib/format.test.ts` | Implemented |
| FR-16 | The pay button sends the payment once, even on a double click | `README.md` (tests section) | [§6](../architecture/06-runtime-view.md) | `frontend/src/pages/ApplicationPage.tsx` | `frontend/src/pages/ApplicationPage.test.tsx` | Implemented |
| FR-17 | The student number is remembered in the browser. A tampered value is ignored. | `README.md` (Using the app), `ASSUMPTIONS.md` (Student identity) | [§8](../architecture/08-crosscutting-concepts.md), [ADR-0004](../adr/0004-identify-students-by-birth-registration-number.md) | `frontend/src/hooks/useStudentId.ts` | `frontend/src/App.test.tsx` | Implemented |
| FR-18 | The API also answers under the /api prefix, so the browser can use one origin on Vercel | `README.md` (Hosting on Vercel), `ASSUMPTIONS.md` (Frontend) | [§7](../architecture/07-deployment-view.md) | `backend/src/SchoolAdmission.Api/Program.cs`, `vercel.json` | `backend/tests/SchoolAdmission.Api.Tests/ClassApiTests.cs` | Implemented |
| FR-19 | Optional limit on writes per client IP per minute, set by `RATE_LIMIT_WRITES_PER_MINUTE`. Off by default. A limited request gets `429`. | `README.md` (configuration), `ASSUMPTIONS.md` (Frontend) | [§8](../architecture/08-crosscutting-concepts.md), [§11](../architecture/11-risks-and-technical-debt.md) | `backend/src/SchoolAdmission.Api/Program.cs` | `backend/tests/SchoolAdmission.Api.Tests/HostingTests.cs` | Implemented |

## Non-functional requirements

| ID | Requirement | Source | Design (arc42 / ADR) | Implementation | Verification | Status |
|----|-------------|--------|----------------------|----------------|--------------|--------|
| NFR-01 | Seats are never oversold, including when two backend processes share one database | `README.md` (What the tests prove, Two backend processes), `ASSUMPTIONS.md` (Concurrency) | [§4](../architecture/04-solution-strategy.md), [§10](../architecture/10-quality-requirements.md), [ADR-0002](../adr/0002-serialise-seat-booking-with-postgres-row-lock.md) | `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs`, `backend/src/SchoolAdmission.Api/Data/AdmissionDbContext.cs` | `backend/tests/SchoolAdmission.Api.Tests/ConcurrencyTests.cs` | Implemented |
| NFR-02 | Simultaneous confirms, cancels and applications on one hold leave consistent counts | `README.md` (What the tests prove), `ASSUMPTIONS.md` (Concurrency) | [§6](../architecture/06-runtime-view.md), [ADR-0002](../adr/0002-serialise-seat-booking-with-postgres-row-lock.md) | `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs` | `backend/tests/SchoolAdmission.Api.Tests/ConcurrencyTests.cs` | Implemented |
| NFR-03 | Bad input is answered with a 4xx status, never a 500 | `README.md` (What the tests prove), `ASSUMPTIONS.md` (Errors) | [§8](../architecture/08-crosscutting-concepts.md), [§10](../architecture/10-quality-requirements.md) | `backend/src/SchoolAdmission.Api/Infrastructure/ApiExceptionHandler.cs`, `backend/src/SchoolAdmission.Api/Program.cs` | `backend/tests/SchoolAdmission.Api.Tests/ClassApiTests.cs`, `backend/tests/SchoolAdmission.Api.Tests/HoldApiTests.cs` | Partial |
| NFR-04 | Every error is an RFC 9457 problem with a stable `code` | `README.md` (Errors), `ASSUMPTIONS.md` (Errors) | [§8](../architecture/08-crosscutting-concepts.md), [ADR-0005](../adr/0005-asp-net-core-minimal-api-with-ef-core-and-postgresql.md) | `backend/src/SchoolAdmission.Api/Infrastructure/ApiError.cs`, `backend/src/SchoolAdmission.Api/Infrastructure/ApiExceptionHandler.cs` | `backend/tests/SchoolAdmission.Api.Tests/HoldApiTests.cs` | Implemented |
| NFR-05 | API responses are never cached and never content-sniffed | Inferred from code | [§8](../architecture/08-crosscutting-concepts.md) | `backend/src/SchoolAdmission.Api/Program.cs` | `backend/tests/SchoolAdmission.Api.Tests/ClassApiTests.cs` | Implemented |
| NFR-06 | The frontend sends a Content-Security-Policy, `X-Frame-Options: DENY`, `nosniff` and `Referrer-Policy: no-referrer` | Inferred from code (`frontend/nginx.conf`, `vercel.json`) | [§8](../architecture/08-crosscutting-concepts.md), [§10](../architecture/10-quality-requirements.md) | `frontend/nginx.conf`, `vercel.json` | None (no automated test) | Implemented |
| NFR-07 | The whole stack starts with one command and needs only Docker | `README.md` (Run it) | [§7](../architecture/07-deployment-view.md) | `docker-compose.yml`, `backend/Dockerfile`, `frontend/Dockerfile` | None (no automated test) | Implemented |
| NFR-08 | Settings come from environment variables. `.env.example` holds placeholder values only. | `README.md` (Configuration), `.env.example` | [§7](../architecture/07-deployment-view.md), [§8](../architecture/08-crosscutting-concepts.md) | `backend/src/SchoolAdmission.Api/Infrastructure/AdmissionOptions.cs`, `backend/src/SchoolAdmission.Api/Infrastructure/DatabaseConnection.cs`, `.env.example` | None (no automated test) | Implemented |
| NFR-09 | A request the server does not answer within 15 seconds shows a plain "cannot reach the server" message | `ASSUMPTIONS.md` (Frontend, Requests time out) | [§8](../architecture/08-crosscutting-concepts.md) | `frontend/src/api/client.ts`, `frontend/src/api/errors.ts` | `frontend/src/api/client.test.ts` | Implemented |
| NFR-10 | Data survives `docker compose down` and `up` (named volume) | `README.md` (Run it) | [§7](../architecture/07-deployment-view.md) | `docker-compose.yml` | None (no automated test) | Implemented |

## Coverage summary

- Requirements: 29 in total, 19 functional (FR) and 10 non-functional (NFR).
- With an automated test: 25 (all 19 FR, and NFR-01, NFR-02, NFR-03, NFR-04, NFR-05 and NFR-09).
- Partial: 1 (NFR-03).
- Not implemented: 0. Unverified: 0.
- Without an automated test: 4 (NFR-06, NFR-07, NFR-08, NFR-10).

Counts come from the test attributes in the repository: 36 backend test methods and 40 frontend
test cases. `README.md` reports 64 backend test cases. The gap between 36 and 64 is most likely
the expanded data-driven cases (inferred). No test was run to write this matrix.

## Gaps

### Requirements without an automated test

- NFR-06: security headers. Present in `frontend/nginx.conf` and `vercel.json`, not checked by a test.
- NFR-07: one-command start. The compose test profiles run the suites, but nothing checks that the stack starts.
- NFR-08: configuration from environment variables and placeholder-only `.env.example`.
- NFR-10: data survives a restart.

### Partly covered

- NFR-03: the NUL and null class-name cases and unknown or malformed hold IDs are tested. Broken Unicode and malformed JSON, which `README.md` lists, are not seen in the test names read for this matrix.

### Documented features with no test

- The health check, GET /health (`README.md`, Run it). Implemented in `backend/src/SchoolAdmission.Api/Program.cs`. No test found.
- The admin page is open. This is not a gap in the code, but `ASSUMPTIONS.md` says a real deployment would protect it (see risk R-02 in [11](../architecture/11-risks-and-technical-debt.md)).

### Documented features missing from the code

- None found in static reading.
- Payment is simulated by design (`ASSUMPTIONS.md`), so it is not counted as missing.
