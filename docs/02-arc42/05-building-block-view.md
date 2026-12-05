# 5. Building block view

This section lists the building blocks and the source folder of each one. The diagrams are in the C4
model: [Level 2: Container](../03-c4-model/02-container.md) for the whole system, and
[Level 3: Component](../03-c4-model/03-component.md) for the inside of each container.

**Last updated**: 2026-12-06

## Level 1: the system

The system has two deployable parts and a database. The Web App is static files that run in the browser.
The API Server is the only code that touches the database. The Database is PostgreSQL 17, with its schema
kept in EF Core migrations. The overview diagram is [C4 Level 2](../03-c4-model/02-container.md).

| Building block | Responsibility | Source path |
|----------------|----------------|-------------|
| Web App (`frontend/`) | Pages, polling, countdown, Bengali messages, storage of the student number | `frontend/` |
| API Server (`backend/src/SchoolAdmission.Api/`) | HTTP endpoints, all admission rules, error mapping, startup migrations, hold expiry sweeper | `backend/src/SchoolAdmission.Api/` |
| Hold Expiry Sweeper | Rewrites `HELD` rows whose time is up to `EXPIRED` every few seconds | `backend/src/SchoolAdmission.Api/Services/HoldExpirySweeper.cs` |
| Database | Stores classes and holds, enforces check constraints and the one-application rule | `backend/src/SchoolAdmission.Api/Data/` (schema through EF Core migrations) |

## Level 2: API Server

The components of the API Server are drawn in [C4 Level 3, API Server](../03-c4-model/03-component.md#api-server).

| Block | Responsibility | Source path |
|-------|----------------|-------------|
| Host Pipeline | Builds the host: CORS, rate limit, body limit, `/api` path base, the health route, startup migrations | `backend/src/SchoolAdmission.Api/Program.cs` |
| Class Endpoints | Routes for creating, listing and reading classes, and for applying for a seat | `backend/src/SchoolAdmission.Api/Endpoints/ClassEndpoints.cs` |
| Hold Endpoints | Routes for reading, confirming and cancelling an application, and for the student's list | `backend/src/SchoolAdmission.Api/Endpoints/HoldEndpoints.cs` |
| Contracts | Request and response shapes of the public API | `backend/src/SchoolAdmission.Api/Contracts/ApiContracts.cs` |
| Admission Service | Validation, seat counting, locking, expiry and the one-application rule | `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs` |
| Domain | Entities and the hold lifecycle (`HELD`, `CONFIRMED`, `EXPIRED`, `CANCELLED`) | `backend/src/SchoolAdmission.Api/Domain/` |
| Data | EF Core model, check constraints, indexes and migrations | `backend/src/SchoolAdmission.Api/Data/AdmissionDbContext.cs` |
| Infrastructure | Problem-details errors, exception mapping, student ID check, database connection and startup migration, options from environment variables | `backend/src/SchoolAdmission.Api/Infrastructure/` |
| Hold Expiry Sweeper | Background job that marks stale holds as expired | `backend/src/SchoolAdmission.Api/Services/HoldExpirySweeper.cs` |

Endpoints of the API (the routes are the same locally and under `/api` on Vercel):

| Route | Purpose | Handled by |
|-------|---------|------------|
| `POST /classes` | Create a class | Class Endpoints |
| `GET /classes` | All classes with seat counts | Class Endpoints |
| `GET /classes/{classId}` | One class with seat counts | Class Endpoints |
| `POST /classes/{classId}/holds` | Apply for a seat | Class Endpoints |
| `GET /holds/{holdId}` | Status of one application (no student header) | Hold Endpoints |
| `POST /holds/{holdId}/confirm` | Pay the fee (confirm) | Hold Endpoints |
| `DELETE /holds/{holdId}` | Cancel an application | Hold Endpoints |
| `GET /me/holds` | The student's applications | Hold Endpoints |
| `GET /health` | Database reachable check | Host Pipeline |

## Level 2: Web App

The components of the Web App are drawn in [C4 Level 3, Web App](../03-c4-model/03-component.md#web-app).

| Block | Responsibility | Source path |
|-------|----------------|-------------|
| App Shell | Navigation, page titles, focus on page change, error boundary per page | `frontend/src/App.tsx`, `frontend/src/main.tsx` |
| Pages | The four screens: class list, create class, application, my applications | `frontend/src/pages/` |
| Hooks | Polling query, countdown clock, stored student ID, hash router | `frontend/src/hooks/` |
| API client | Calls the backend, sets `X-Student-Id`, times out after 15 seconds, maps errors to messages | `frontend/src/api/client.ts`, `frontend/src/api/errors.ts`, `frontend/src/api/types.ts` |
| Config | Reads the backend URL at run time, then at build time, then the default | `frontend/src/config.ts` |
| Lib | Formatting (Bengali digits and statuses) and the server-clock offset | `frontend/src/lib/format.ts`, `frontend/src/lib/clock.ts` |
| Components | Shared UI pieces | `frontend/src/components/` |

## Important interfaces

- The JSON API between the Web App and the API Server (table above). Every student request carries `X-Student-Id`.
- The database interface between the API Server and the Database: row locks (`SELECT ... FOR UPDATE`,
  `FOR UPDATE SKIP LOCKED`) and a PostgreSQL advisory lock during migrations.
- The runtime config file `config.js`, written by `frontend/docker/40-runtime-config.sh` from `API_BASE_URL`.

Level 3 of the Web App and the API Server is drawn in the C4 model, so it is not repeated here.

**Evidence:** `backend/src/SchoolAdmission.Api/Program.cs`, `backend/src/SchoolAdmission.Api/Endpoints/ClassEndpoints.cs`,
`backend/src/SchoolAdmission.Api/Endpoints/HoldEndpoints.cs`, `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs`,
`backend/src/SchoolAdmission.Api/Services/HoldExpirySweeper.cs`, `frontend/src/App.tsx`, `frontend/src/api/client.ts`,
`frontend/src/config.ts`
