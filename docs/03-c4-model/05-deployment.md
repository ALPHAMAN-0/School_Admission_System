# C4 Deployment view: where the containers run

This supplementary diagram shows the two ways the system runs: the local Docker Compose stack, and the
public deployment on Vercel with a managed PostgreSQL. It is for developers and operators. The
containers are the same in both; only the nodes they run on differ.

```mermaid
flowchart TB
    browserL["<b>Web browser</b><br/>[Client]<br/>Loads the Web App and calls the API"]
    subgraph local ["Developer machine [Deployment node: Docker Compose project school-admission]"]
        webL["<b>Web App</b><br/>[Container: nginx 1.29 serving the React build]<br/>Host port 3000"]
        apiL["<b>API Server</b><br/>[Container: ASP.NET Core on .NET 10]<br/>Host port 8080"]
        api2L["<b>API Server</b><br/>[Container: second process, profile multi]<br/>Host port 8081"]
        dbL[("<b>Database</b><br/>[Container: PostgreSQL 17]<br/>Named volume pgdata")]
    end
    subgraph vercel ["Vercel platform [Deployment node: serverless hosting, Beta services]"]
        webV["<b>Web App</b><br/>[Container: static files from the Vite build]<br/>Served at the site root"]
        apiV["<b>API Server</b><br/>[Container: backend/Dockerfile]<br/>Served at /api"]
    end
    subgraph neon ["Managed PostgreSQL [Deployment node: Vercel Marketplace, Neon]"]
        dbV[("<b>Database</b><br/>[Container: PostgreSQL 17]")]
    end

    browserL -->|"Loads the app from port 3000<br/>[HTTP]"| webL
    browserL -->|"Calls the API on port 8080<br/>[HTTP JSON]"| apiL
    browserL -->|"Calls the API on port 8081<br/>[HTTP JSON]"| api2L
    apiL -->|"Connects with ConnectionStrings__Default<br/>[SQL over TCP, Npgsql]"| dbL
    api2L -->|"Connects with ConnectionStrings__Default<br/>[SQL over TCP, Npgsql]"| dbL
    browserL -->|"Loads the app from the site root<br/>[HTTPS]"| webV
    browserL -->|"Calls /api/*<br/>[HTTPS JSON]"| apiV
    apiV -->|"Connects with DATABASE_URL<br/>[SQL over TCP, Npgsql]"| dbV

    classDef c4container fill:#438dd5,stroke:#2e6295,color:#ffffff
    classDef c4external fill:#999999,stroke:#6b6b6b,color:#ffffff
    class webL,apiL,api2L,dbL,webV,apiV,dbV c4container
    class browserL c4external
    style local fill:none,stroke:#444444
    style vercel fill:none,stroke:#444444
    style neon fill:none,stroke:#444444
```

## Elements

| Element | Type | Where it runs | Details |
|---------|------|---------------|---------|
| Web App (local) | Container | Developer machine, Compose service `frontend` | nginx 1.29 serves the built files. At start it writes `config.js` from `API_BASE_URL`. |
| API Server (local) | Container | Developer machine, Compose service `backend` | Listens on container port 8080, published on host port `BACKEND_PORT` (default 8080). |
| API Server (second process) | Container | Developer machine, Compose service `backend-2`, profile `multi` | Same image, same database. Published on `BACKEND_2_PORT` (default 8081). |
| Database (local) | Container | Developer machine, Compose service `db` | `postgres:17-alpine` with a health check and the named volume `pgdata`. Data survives `docker compose down`. |
| Web App (Vercel) | Container | Vercel platform, service `frontend` | Static Vite build made with `VITE_API_BASE_URL=/api`. |
| API Server (Vercel) | Container | Vercel platform, service `backend` | Built from `backend/Dockerfile`. Receives `/api/*` from the rewrite rule. |
| Database (managed) | Container | Managed PostgreSQL | Provides `DATABASE_URL` and `DATABASE_URL_UNPOOLED` to the project. |

## Relationships

| From | To | Description | Protocol / technology |
|------|----|-------------|-----------------------|
| Web browser | Web App (local) | Loads the app | HTTP |
| Web browser | API Server (local) | Calls the API. The URL is set by `API_BASE_URL`. | HTTP JSON |
| API Server (local) | Database (local) | Reads and writes using `ConnectionStrings__Default` | SQL over TCP, Npgsql |
| API Server (second process) | Database (local) | Same database as the first process | SQL over TCP, Npgsql |
| Web browser | Web App (Vercel) | Loads the app from the site root | HTTPS |
| Web browser | API Server (Vercel) | Calls the API under `/api` on the same origin | HTTPS JSON |
| API Server (Vercel) | Database (managed) | Reads and writes using `DATABASE_URL` | SQL over TCP, Npgsql |

## Build and run

Local: `docker compose up --build` (from `README.md`). The same stack with a second API process:
`docker compose --profile multi up --build`.

Hosted: `vercel link`, then `vercel deploy --prod` from a local clone (from `README.md`). `.vercelignore`
keeps `.env*` files, PDFs and build output out of the upload.

Production hosting details are in [arc42 section 7](../02-arc42/07-deployment-view.md). The choice of
Vercel is recorded in [ADR-0007](../04-adr/0007-host-on-vercel-services-with-same-origin-api.md).

**Evidence:** `docker-compose.yml`, `backend/Dockerfile`, `frontend/Dockerfile`, `vercel.json`,
`.vercelignore`, `README.md` (Run it, Hosting on Vercel), `.env.example`
