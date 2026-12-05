# 5. Building block view

**Last updated**: 2026-12-05

## Level 1: the system

The system has two deployable parts and a database. The frontend is static files. The backend is
the only code that touches the database.

```mermaid
flowchart TB
    subgraph browser["Browser"]
        spa["Frontend SPA (React)"]
    end
    subgraph server["Server side"]
        api["Backend API (ASP.NET Core)"]
        sweeper["Hold expiry sweeper (background service)"]
    end
    db[("PostgreSQL 17")]

    spa -->|"HTTP JSON"| api
    api --> db
    sweeper --> db
```

| Block | Responsibility | Source path |
|-------|----------------|-------------|
| Frontend SPA | Pages, polling, countdown, Bengali messages, storage of the student number | `frontend/` |
| Backend API | HTTP endpoints, all admission rules, error mapping, startup migrations | `backend/src/SchoolAdmission.Api/` |
| Hold expiry sweeper | Rewrites `HELD` rows whose time is up to `EXPIRED` every few seconds | `backend/src/SchoolAdmission.Api/Services/HoldExpirySweeper.cs` |
| Database | Stores classes and holds, enforces check constraints and the one-application rule | `backend/src/SchoolAdmission.Api/Data/` (schema through EF Core migrations) |

## Level 2: backend

```mermaid
flowchart TB
    program["Program.cs (pipeline and configuration)"]
    endpoints["Endpoints (ClassEndpoints and HoldEndpoints)"]
    contracts["Contracts (request and response records)"]
    service["AdmissionService (all rules)"]
    domain["Domain (SchoolClass, AdmissionHold, HoldStatus)"]
    data["Data (AdmissionDbContext and migrations)"]
    infra["Infrastructure (errors, student ID, options, startup)"]
    sweeper["HoldExpirySweeper"]

    program --> endpoints
    endpoints --> service
    endpoints --> infra
    service --> contracts
    service --> domain
    service --> data
    service --> infra
    sweeper --> data
    sweeper --> infra
    data --> domain
```

| Block | Responsibility | Source path |
|-------|----------------|-------------|
| Program | Builds the host: CORS, rate limit, body limit, /api path prefix, the health route, startup migrations | `backend/src/SchoolAdmission.Api/Program.cs` |
| Class endpoints | Routes for creating, listing and reading classes, and for applying for a seat | `backend/src/SchoolAdmission.Api/Endpoints/ClassEndpoints.cs` |
| Hold endpoints | Routes for reading, confirming and cancelling an application, and for the student's list | `backend/src/SchoolAdmission.Api/Endpoints/HoldEndpoints.cs` |
| Contracts | Request and response shapes of the public API | `backend/src/SchoolAdmission.Api/Contracts/ApiContracts.cs` |
| AdmissionService | Validation, seat counting, locking, expiry and the one-application rule | `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs` |
| Domain | Entities and the hold lifecycle (`HELD`, `CONFIRMED`, `EXPIRED`, `CANCELLED`) | `backend/src/SchoolAdmission.Api/Domain/` |
| Data | EF Core model, check constraints, indexes and migrations | `backend/src/SchoolAdmission.Api/Data/AdmissionDbContext.cs` |
| Infrastructure | Problem-details errors, exception mapping, student ID check, database connection and startup migration, options from environment variables | `backend/src/SchoolAdmission.Api/Infrastructure/` |
| HoldExpirySweeper | Background job that marks stale holds as expired | `backend/src/SchoolAdmission.Api/Services/HoldExpirySweeper.cs` |

## Level 2: frontend

```mermaid
flowchart TB
    shell["App shell and hash router (App.tsx)"]
    pages["Pages (class list, create class, application, my applications)"]
    hooks["Hooks (polling, clock, student ID, router)"]
    api["API client (fetch, timeout, error mapping)"]
    lib["Lib (format and server clock)"]
    comps["Components (status badge, alert, error boundary, student ID bar)"]

    shell --> pages
    shell --> comps
    pages --> hooks
    pages --> api
    pages --> lib
    hooks --> api
    hooks --> lib
```

| Block | Responsibility | Source path |
|-------|----------------|-------------|
| App shell | Navigation, page titles, focus on page change, error boundary per page | `frontend/src/App.tsx`, `frontend/src/main.tsx` |
| Pages | The four screens: class list, create class, application, my applications | `frontend/src/pages/` |
| Hooks | Polling query, countdown clock, stored student ID, hash router | `frontend/src/hooks/` |
| API client | Calls the backend, sets `X-Student-Id`, times out after 15 seconds, maps errors to messages | `frontend/src/api/client.ts`, `frontend/src/api/errors.ts`, `frontend/src/api/types.ts` |
| Config | Reads the backend URL at run time, then at build time, then the default | `frontend/src/config.ts` |
| Lib | Formatting (Bengali digits and statuses) and the server-clock offset | `frontend/src/lib/format.ts`, `frontend/src/lib/clock.ts` |
| Components | Shared UI pieces | `frontend/src/components/` |

Level 3 is not documented: the repository has no further split that needs a diagram.
