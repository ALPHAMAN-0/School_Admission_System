# C4 Level 3: Component, inside the API Server and the Web App

This page zooms into the two containers with real internal structure: the API Server (section 1) and
the Web App (section 2). The Database is one container with no internal split, so it has no component
diagram: its schema is in [Level 4](04-code.md) and in arc42 section 8.

## API Server

This diagram is for developers. It shows the main components of the ASP.NET Core API and how a request
moves through them. The rules live in one place, the Admission Service.

```mermaid
flowchart TB
    web["<b>Web App</b><br/>[Container: React]"]
    db[("<b>Database</b><br/>[Container: PostgreSQL 17]")]
    subgraph apiBoundary ["API Server [Container: ASP.NET Core on .NET 10]"]
        host["<b>Host Pipeline</b><br/>[Component: Program.cs]<br/>Body limit, CORS, write rate limit, /api prefix, health route"]
        classes["<b>Class Endpoints</b><br/>[Component: minimal API routes]<br/>Creates, lists and reads classes, and applies for a seat"]
        holds["<b>Hold Endpoints</b><br/>[Component: minimal API routes]<br/>Reads, confirms and cancels an application; lists a student's applications"]
        service["<b>Admission Service</b><br/>[Component: C#]<br/>All admission rules, seat counting and row locks"]
        ctx["<b>Admission DbContext</b><br/>[Component: EF Core]<br/>Table mapping, check constraints and indexes"]
        errors["<b>Exception Handler</b><br/>[Component: IExceptionHandler]<br/>Maps errors to RFC 9457 problem details with a stable code"]
        init["<b>Database Initializer</b><br/>[Component: startup code]<br/>Waits for the database and applies migrations under an advisory lock"]
        sweeper["<b>Hold Expiry Sweeper</b><br/>[Component: BackgroundService]<br/>Marks HELD rows whose time is up as EXPIRED"]
    end

    web -->|"Calls the JSON API<br/>[JSON over HTTPS]"| host
    host -->|"Routes class requests to"| classes
    host -->|"Routes hold requests to"| holds
    host -->|"Maps unexpected errors using"| errors
    host -->|"Applies migrations at start using"| init
    host -->|"Starts in the background"| sweeper
    classes -->|"Delegates rules to"| service
    holds -->|"Delegates rules to"| service
    service -->|"Reads and writes through"| ctx
    sweeper -->|"Marks stale holds through"| ctx
    ctx -->|"Reads and writes using<br/>[SQL over TCP]"| db
    init -->|"Applies schema changes using<br/>[SQL over TCP]"| db

    classDef c4container fill:#438dd5,stroke:#2e6295,color:#ffffff
    classDef c4component fill:#85bbf0,stroke:#5d82a8,color:#000000
    class web,db c4container
    class host,classes,holds,service,ctx,errors,init,sweeper c4component
    style apiBoundary fill:none,stroke:#444444,stroke-dasharray:5 5
```

### Elements

| Element | Type | Technology | Responsibility | Source path |
|---------|------|------------|----------------|-------------|
| Host Pipeline | Component | ASP.NET Core host | Builds the app: 16 KB body limit, CORS, write rate limit, `/api` path base, health route (`GET /health`), startup migration | `backend/src/SchoolAdmission.Api/Program.cs` |
| Class Endpoints | Component | Minimal API | Routes `POST /classes`, `GET /classes`, `GET /classes/{classId}` and `POST /classes/{classId}/holds` | `backend/src/SchoolAdmission.Api/Endpoints/ClassEndpoints.cs` |
| Hold Endpoints | Component | Minimal API | Routes `GET /holds/{holdId}`, `POST /holds/{holdId}/confirm`, `DELETE /holds/{holdId}` and `GET /me/holds`, and checks the student header | `backend/src/SchoolAdmission.Api/Endpoints/HoldEndpoints.cs` |
| Admission Service | Component | C# | Validates input, takes the class row lock, expires stale holds, enforces one application per student per class, counts seats, confirms and cancels | `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs` |
| Admission DbContext | Component | EF Core 10 | Maps the two tables, check constraints, the partial unique index and the indexes | `backend/src/SchoolAdmission.Api/Data/AdmissionDbContext.cs` |
| Exception Handler | Component | `IExceptionHandler` | Turns any exception into a problem response with a stable `code`; a bad request is always a 4xx | `backend/src/SchoolAdmission.Api/Infrastructure/ApiExceptionHandler.cs` |
| Database Initializer | Component | Startup code | Waits for the database, takes a PostgreSQL advisory lock, applies EF Core migrations | `backend/src/SchoolAdmission.Api/Infrastructure/DatabaseInitializer.cs` |
| Hold Expiry Sweeper | Component | `BackgroundService` | Every `HOLD_SWEEP_INTERVAL_SECONDS`, rewrites stale `HELD` rows to `EXPIRED` using `FOR UPDATE SKIP LOCKED` | `backend/src/SchoolAdmission.Api/Services/HoldExpirySweeper.cs` |

### Relationships

| From | To | Description | Protocol / technology |
|------|----|-------------|-----------------------|
| Web App | Host Pipeline | Calls the JSON API | JSON over HTTPS |
| Host Pipeline | Class Endpoints | Routes class requests | In-process |
| Host Pipeline | Hold Endpoints | Routes hold requests | In-process |
| Host Pipeline | Exception Handler | Maps unexpected errors | In-process |
| Host Pipeline | Database Initializer | Applies migrations before serving | In-process |
| Host Pipeline | Hold Expiry Sweeper | Starts the background job | In-process |
| Class Endpoints | Admission Service | Delegates rules | In-process |
| Hold Endpoints | Admission Service | Delegates rules | In-process |
| Admission Service | Admission DbContext | Reads and writes through | In-process |
| Hold Expiry Sweeper | Admission DbContext | Marks stale holds through | In-process |
| Admission DbContext | Database | Reads and writes | SQL over TCP, Npgsql |
| Database Initializer | Database | Applies schema changes | SQL over TCP, Npgsql |

## Web App

This diagram is for developers. It shows the React app's main parts. The pages use one API client for
all calls, so timeouts and error messages are handled in one place.

```mermaid
flowchart TB
    api["<b>API Server</b><br/>[Container: ASP.NET Core]"]
    subgraph webBoundary ["Web App [Container: React, Vite, nginx]"]
        shell["<b>App Shell</b><br/>[Component: React]<br/>Navigation, page titles, focus on page change, error boundary"]
        pages["<b>Pages</b><br/>[Component: React]<br/>Class list, create class, application, my applications"]
        polling["<b>Polling Queries</b><br/>[Component: React hook]<br/>Refreshes data every 3 or 5 seconds, skips hidden tabs"]
        store["<b>Student ID Store</b><br/>[Component: React hook]<br/>Keeps a valid 17-digit number in localStorage"]
        client["<b>API Client</b><br/>[Component: TypeScript]<br/>Sets the student header, 15 second timeout, maps errors to messages"]
        config["<b>Runtime Config</b><br/>[Component: TypeScript]<br/>Reads the backend URL: runtime, then build time, then the default"]
    end

    shell -->|"Shows the current page"| pages
    pages -->|"Loads live data through"| polling
    pages -->|"Reads and stores the student number through"| store
    pages -->|"Calls the API through"| client
    polling -->|"Calls the API through"| client
    client -->|"Reads the backend URL from"| config
    client -->|"Calls the JSON API using<br/>[JSON over HTTPS]"| api

    classDef c4container fill:#438dd5,stroke:#2e6295,color:#ffffff
    classDef c4component fill:#85bbf0,stroke:#5d82a8,color:#000000
    class api c4container
    class shell,pages,polling,store,client,config c4component
    style webBoundary fill:none,stroke:#444444,stroke-dasharray:5 5
```

### Elements

| Element | Type | Technology | Responsibility | Source path |
|---------|------|------------|----------------|-------------|
| App Shell | Component | React | Navigation, page titles, focus management, one error boundary per page | `frontend/src/App.tsx`, `frontend/src/main.tsx` |
| Pages | Component | React | Four pages: class list, create class, application, my applications | `frontend/src/pages/` |
| Polling Queries | Component | React hook | Fetches now and then on a timer; a tick is skipped while a request runs; paused in hidden tabs | `frontend/src/hooks/usePolledQuery.ts` |
| Student ID Store | Component | React hook | Keeps the number in `localStorage` and ignores a stored value that is not 17 digits | `frontend/src/hooks/useStudentId.ts` |
| API Client | Component | TypeScript | Calls the API, sets `X-Student-Id`, times out after 15 seconds, maps errors | `frontend/src/api/client.ts`, `frontend/src/api/errors.ts` |
| Runtime Config | Component | TypeScript | Reads the backend URL at run time, then at build time, then from the default | `frontend/src/config.ts` |

### Relationships

| From | To | Description | Protocol / technology |
|------|----|-------------|-----------------------|
| App Shell | Pages | Shows the current page | In-process |
| Pages | Polling Queries | Loads live data | In-process |
| Pages | Student ID Store | Reads and stores the student number | In-process |
| Pages | API Client | Calls the API | In-process |
| Polling Queries | API Client | Calls the API | In-process |
| API Client | Runtime Config | Reads the backend URL | In-process |
| API Client | API Server | Calls the JSON API | JSON over HTTPS |

The Web App has no component diagram below this level: the repository has no further split that needs one.

**Evidence:** `backend/src/SchoolAdmission.Api/Program.cs`, `backend/src/SchoolAdmission.Api/Endpoints/`,
`backend/src/SchoolAdmission.Api/Services/`, `backend/src/SchoolAdmission.Api/Data/AdmissionDbContext.cs`,
`backend/src/SchoolAdmission.Api/Infrastructure/`, `frontend/src/App.tsx`, `frontend/src/hooks/`,
`frontend/src/api/client.ts`, `frontend/src/config.ts`
