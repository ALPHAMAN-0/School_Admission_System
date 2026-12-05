# C4 Level 2: Container, School Admission System

This diagram zooms into the system box and shows its three containers: the Web App in the browser,
the API Server, and the Database. It is for technical people. The containers are the deployable and
runnable parts, not Docker containers, although each one is also a Docker image in the local setup.

```mermaid
flowchart TB
    admin(["<b>School admin</b><br/>[Person]"])
    guardian(["<b>Guardian or student</b><br/>[Person]"])
    subgraph boundary ["School Admission System [Software System]"]
        web["<b>Web App</b><br/>[Container: React 19, Vite, nginx 1.29]<br/>Pages for classes, applications and the student's list"]
        api["<b>API Server</b><br/>[Container: ASP.NET Core on .NET 10]<br/>Admission rules and the JSON API"]
        db[("<b>Database</b><br/>[Container: PostgreSQL 17]<br/>Classes and seat holds")]
    end

    admin -->|"Uses<br/>[HTTPS]"| web
    guardian -->|"Uses<br/>[HTTPS]"| web
    web -->|"Calls the JSON API with the X-Student-Id header<br/>[JSON over HTTPS]"| api
    api -->|"Reads and writes seat holds using row locks<br/>[SQL over TCP, Npgsql]"| db

    classDef c4person fill:#08427b,stroke:#052e56,color:#ffffff
    classDef c4container fill:#438dd5,stroke:#2e6295,color:#ffffff
    class admin,guardian c4person
    class web,api,db c4container
    style boundary fill:none,stroke:#444444,stroke-dasharray:5 5
```

## Elements

| Element | Type | Technology | Responsibility |
|---------|------|------------|----------------|
| School admin | Person | Web browser | Uses the Web App to create classes and see seat counts. |
| Guardian or student | Person | Web browser | Uses the Web App to apply, pay, cancel and list applications. |
| Web App | Container (single-page app) | React 19, TypeScript, Vite, nginx 1.29 | Renders the four pages, polls for live data, keeps the student number in the browser, and reads the backend URL when the container starts. |
| API Server | Container (web API) | ASP.NET Core minimal APIs, .NET 10, EF Core 10, Npgsql | Applies all admission rules, locks seats, expires holds, and returns RFC 9457 problem details for errors. |
| Database | Container (data store) | PostgreSQL 17 | Stores the classes and holds, and enforces check constraints and a one-application-per-class index. |

## Relationships

| From | To | Description | Protocol / technology |
|------|----|-------------|-----------------------|
| School admin | Web App | Uses the pages | HTTPS |
| Guardian or student | Web App | Uses the pages | HTTPS |
| Web App | API Server | Calls the JSON API. Sends the student number in the `X-Student-Id` header on student requests. The URL comes from `API_BASE_URL` (local) or `/api` (Vercel). | JSON over HTTPS |
| API Server | Database | Reads and writes classes and holds. Takes row locks for seat accounting. Runs migrations at start. | SQL over TCP, Npgsql |

Notes:

- The browser calls the API server directly. The Web App does not call the database.
- On Vercel the Web App and the API Server share one origin, so no cross-origin call is made
  (see [ADR-0007](../04-adr/0007-host-on-vercel-services-with-same-origin-api.md)).
- Two API Server processes may share one database (`docker compose --profile multi`). See
  [ADR-0002](../04-adr/0002-serialise-seat-booking-with-postgres-row-lock.md).

**Evidence:** `frontend/nginx.conf`, `frontend/Dockerfile`, `backend/Dockerfile`,
`backend/src/SchoolAdmission.Api/SchoolAdmission.Api.csproj`, `frontend/package.json`,
`docker-compose.yml`, `frontend/src/api/client.ts`
