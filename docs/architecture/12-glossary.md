# 12. Glossary

**Last updated**: 2026-12-05

| Term | Meaning in this project |
|------|-------------------------|
| Admission | A confirmed application: the fee has been paid in time. Status `CONFIRMED`. |
| Application | The student's request for a seat in one class. Stored as a hold. Shown to the user as "application" (আবেদন). |
| Birth registration number | The student's 17-digit identity number. Sent in the `X-Student-Id` header. It is personal data. |
| Class | One admission group with a fixed number of seats. Each shift is its own class (for example Class 6, morning shift). |
| Confirm | Pay the fee (simulated). Turns a `HELD` hold into `CONFIRMED`. |
| Hold | A seat reserved for one student in one class for a limited time. The database row behind an application. |
| Hold duration | The time a seat stays held, set by `HOLD_DURATION_SECONDS` (default 600). |
| Expired | A hold whose time is up before payment. The seat is free again. Status `EXPIRED`. |
| Seat | One place in a class. Counted as held, confirmed or free. |
| Sweeper | The background service that marks stale `HELD` rows as `EXPIRED` (`HoldExpirySweeper`). |
| Row lock | A PostgreSQL lock on one row, taken with `SELECT ... FOR UPDATE`. Other transactions wait for it. |
| Advisory lock | A PostgreSQL lock with an application-chosen number. Used so that migrations run once. |
| Problem details | The RFC 9457 format of error responses (application/problem+json). |
| Stable code | The `code` field in an error response, for example `NO_SEATS_AVAILABLE`. The UI maps it to a message. |
| Minimal API | The ASP.NET Core style used for the endpoints: route handlers written as lambdas. |
| EF Core | Entity Framework Core, the .NET data access library and migrations tool. |
| Npgsql | The .NET driver for PostgreSQL. |
| Runtime config | The backend URL that the frontend reads when the container starts (`config.js`). |
| Polling | Asking the server for fresh data on a timer, every 3 or 5 seconds. |
| Hash router | Page navigation that uses the part of the URL after `#`, so no server routing is needed. |
| Rewrite | A Vercel routing rule that sends requests under the /api prefix to the backend service. |
| Service (Vercel) | One deployable part of a Vercel project. This project has a `frontend` service and a `backend` service. |
| ADR | Architecture decision record. A short document that records one decision. See [docs/adr](../adr/README.md). |
| arc42 | The architecture documentation template used in this folder. |
| RTM | Requirements traceability matrix. See [docs/requirements](../requirements/traceability-matrix.md). |
| Mermaid | The diagram language used in these documents. It renders on GitHub. |
