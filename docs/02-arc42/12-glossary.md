# 12. Glossary

This section defines the domain terms used in the code and documents, and the acronyms used in
these pages. Names of parts match the [C4 model](../03-c4-model/README.md). Terms are sorted alphabetically.

**Last updated**: 2026-12-06

| Term | Definition |
|------|------------|
| Admission | A confirmed application: the fee has been paid in time. Status `CONFIRMED`. |
| ADR | Architecture decision record. A short document that records one decision, its options and its consequences. See [docs/04-adr](../04-adr/README.md). |
| Advisory lock | A PostgreSQL lock with an application-chosen number. Used so that migrations run once. |
| API Server | The ASP.NET Core API that applies the admission rules. See [C4 Level 2](../03-c4-model/02-container.md). |
| Application | The student's request for a seat in one class. Stored as a hold. Shown to the user as "application" (আবেদন). |
| arc42 | The architecture documentation template used in the twelve sections of this folder. See [the index](README.md). |
| Birth registration number | The student's 17-digit identity number. Sent in the `X-Student-Id` header. It is personal data. |
| C4 model | A way to draw software architecture at four zoom levels: context, container, component and code, plus deployment. See [docs/03-c4-model](../03-c4-model/README.md). |
| Class | One admission group with a fixed number of seats. Each shift is its own class (for example Class 6, morning shift). |
| Component (C4) | A main part inside one container, such as an endpoint group, a service or a React hook. See [Level 3](../03-c4-model/03-component.md). |
| Confirm | Pay the fee (simulated). Turns a `HELD` hold into `CONFIRMED`. |
| Container (C4) | A part that runs or stores data separately: a web app, a web API or a database. It is not the same as a Docker container. See [Level 2](../03-c4-model/02-container.md). |
| Docker Compose | The tool that starts the local stack from `docker-compose.yml`. |
| EF Core | Entity Framework Core, the .NET data access library and migrations tool. |
| Expired | A hold whose time is up before payment. The seat is free again. Status `EXPIRED`. |
| Hash router | Page navigation that uses the part of the URL after `#`, so no server routing is needed. |
| Hold | A seat reserved for one student in one class for a limited time. The database row behind an application. |
| Hold duration | The time a seat stays held, set by `HOLD_DURATION_SECONDS` (default 600). |
| MADR | Markdown Architectural Decision Records, the format used by the ADRs in this folder. See [the MADR site](https://adr.github.io/madr/). |
| Managed PostgreSQL | The hosted PostgreSQL used by the Vercel deployment (Neon, from the Vercel Marketplace). See [C4 deployment](../03-c4-model/05-deployment.md). |
| Mermaid | The diagram language used in these documents. It renders on GitHub. |
| Minimal API | The ASP.NET Core style used for the endpoints: route handlers written as lambdas. |
| Npgsql | The .NET driver for PostgreSQL. |
| Polling | Asking the server for fresh data on a timer, every 3 or 5 seconds. |
| Problem details | The RFC 9457 format of error responses (application/problem+json). |
| Rewrite | A Vercel routing rule that sends requests under the /api prefix to the backend service. |
| Row lock | A PostgreSQL lock on one row, taken with `SELECT ... FOR UPDATE`. Other transactions wait for it. |
| RTM | Requirements traceability matrix: each requirement linked to its design, its code, its tests and its status. See [docs/05-rtm](../05-rtm/README.md). |
| Runtime config | The backend URL that the frontend reads when the container starts (`config.js`). |
| Seat | One place in a class. Counted as held, confirmed or free. |
| Service (Vercel) | One deployable part of a Vercel project. This project has a `frontend` service and a `backend` service. |
| Stable code | The `code` field in an error response, for example `NO_SEATS_AVAILABLE`. The UI maps it to a message. |
| Sweeper | The background service that marks stale `HELD` rows as `EXPIRED` (`HoldExpirySweeper`). |
| Web App | The React single-page app that students and admins use in the browser. See [C4 Level 2](../03-c4-model/02-container.md). |

**Evidence:** `README.md`, `ASSUMPTIONS.md`, `backend/src/SchoolAdmission.Api/Domain/`, `frontend/src/hooks/`,
`vercel.json`, `docs/03-c4-model/README.md`
