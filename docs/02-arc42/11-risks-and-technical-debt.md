# 11. Risks and technical debt

This section lists the risks found in the code, the configuration and the design notes. Each one comes
from something visible in the repository. The mitigations are suggestions, and nothing here has been
tested beyond what the repository states. The rows are in the order they were found; the summary at the
end ranks the most important ones.

**Last updated**: 2026-12-06

| ID | Risk or debt | Evidence | Impact | Suggested mitigation |
|----|--------------|----------|--------|----------------------|
| R-01 | Anyone who knows a 17-digit number can apply, confirm or cancel for that student | `backend/src/SchoolAdmission.Api/Infrastructure/StudentIdentity.cs`, `ASSUMPTIONS.md` (Student identity), [ADR-0004](../04-adr/0004-identify-students-by-birth-registration-number.md) | High | Add real student authentication before any real use. Until then, treat the system as a demo. |
| R-02 | The admin page and the create-class endpoint are open to anyone | `backend/src/SchoolAdmission.Api/Endpoints/ClassEndpoints.cs`, `ASSUMPTIONS.md` (No admin login) | High | Protect class creation with an admin login or a server-side key. |
| R-03 | Personal data (birth registration numbers) is stored in plain text and kept in the browser | `holds.student_id` in `backend/src/SchoolAdmission.Api/Data/AdmissionDbContext.cs`, `frontend/src/hooks/useStudentId.ts` | High | Limit what is stored, encrypt at rest where the platform allows, set a retention rule and document a deletion process. |
| R-04 | Payment is simulated. Pressing pay confirms the admission. | `AdmissionService.ConfirmHoldAsync`, `ASSUMPTIONS.md` | High for real use | Connect a real payment provider. Confirm only after the provider reports success, ideally from a verified callback. |
| R-05 | Several defaults are unsafe for a public deployment: CORS allows any origin, the write rate limit is off, and local default database passwords are in the repository | `backend/src/SchoolAdmission.Api/Program.cs`, `RATE_LIMIT_WRITES_PER_MINUTE` default `0`, `docker-compose.yml`, `.env.example`, `backend/src/SchoolAdmission.Api/appsettings.Development.json`, `README.md` (tests section) | Medium | Set `CORS_ALLOWED_ORIGINS`, set `RATE_LIMIT_WRITES_PER_MINUTE`, and set real database credentials through the platform. Do not reuse the local defaults. |
| R-06 | Stored status can lag behind the true status, because expiry is computed on read and the sweeper runs every few seconds | `backend/src/SchoolAdmission.Api/Services/HoldExpirySweeper.cs`, [ADR-0003](../04-adr/0003-compute-hold-expiry-on-read.md) | Low | Any report or query outside the API must apply the same time check. |
| R-07 | Applications to one class run one after another (row lock). A very popular class can slow down. | [ADR-0002](../04-adr/0002-serialise-seat-booking-with-postgres-row-lock.md) | Medium | Measure under load before a real launch. Keep the lock short. Return `503` with `Retry-After` when the lock times out (already done). |
| R-08 | The "my applications" list is capped at the 500 most recent holds per student, with no paging and no notice to the client | `MaxHoldsPerStudentListing` in `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs` | Low | Add paging, or tell the client when the list is cut. Unlikely to matter for one student. |
| R-09 | Clock accuracy: several backend processes must agree on time for the expiry rule to hold | [ADR-0003](../04-adr/0003-compute-hold-expiry-on-read.md), `ASSUMPTIONS.md` | Low | Run on one host or with synchronised clocks. |
| R-10 | Vercel services are marked Beta. Paused instances and many start-ups run migrations each time, although an advisory lock protects them. | `README.md` (Hosting on Vercel), `backend/src/SchoolAdmission.Api/Infrastructure/DatabaseInitializer.cs`, [ADR-0007](../04-adr/0007-host-on-vercel-services-with-same-origin-api.md) | Low | Watch the platform status. Check migration logs after deployment. |
| R-11 | A known advisory in the `picomatch` package (ReDoS, GHSA-fc5q-39xc-vjpf) is pulled in by Vite and Vitest. It affects build and test tools, not the shipped app. No fixed version exists. | `ASSUMPTIONS.md` (Known limitation) | Low | Watch for an upstream fix and update Vite and Vitest when one is available. |
| R-12 | Some requirements have no automated test: the health endpoint, the security headers, the default configuration, the database settings and the two-process profile | [RTM](../05-rtm/README.md) | Low | Add a test for `GET /health`. Add a check for the response headers in CI. |
| R-13 | No CI workflow is in the repository, so the tests run only when someone runs them | Repository root (no GitHub workflow folder) | Medium | Add a CI workflow that runs both test suites on each pull request. |

## Technical debt summary

- R-02 (admin access) and R-01 (student identity) are the main functional gaps for a real deployment.
- R-12 and R-13 are the main gaps in verification.

**Evidence:** the files named in the Evidence column of each row, `ASSUMPTIONS.md`, `README.md`, `docker-compose.yml`
