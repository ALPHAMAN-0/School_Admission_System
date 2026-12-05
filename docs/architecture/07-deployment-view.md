# 7. Deployment view

**Last updated**: 2026-12-05

Two deployments exist: a local Docker Compose stack and a Vercel project. Both run the same
backend and frontend code. No CI workflow is in the repository (no GitHub workflow folder), so builds
and tests are run by hand.

## Local: Docker Compose

```mermaid
flowchart LR
    user["Developer browser"]
    subgraph compose["docker compose project school-admission"]
        fe["frontend (nginx, container port 80, host 3000)"]
        be["backend (ASP.NET, container port 8080, host 8080)"]
        be2["backend-2 (profile multi, host 8081)"]
        db[("db (postgres 17, volume pgdata)")]
    end

    user -->|"localhost 3000"| fe
    user -->|"localhost 8080"| be
    user -->|"localhost 8081"| be2
    be --> db
    be2 --> db
```

| Service | Image or build | Profile | Purpose |
|---------|----------------|---------|---------|
| `db` | `postgres:17-alpine` | default | PostgreSQL with a health check and a named volume |
| `backend` | `backend/Dockerfile`, target `runtime` | default | The API |
| `frontend` | `frontend/Dockerfile`, target `runtime` | default | The static UI behind nginx |
| `backend-2` | `backend/Dockerfile`, target `runtime` | `multi` | A second backend process on the same database (described as a bonus in `README.md`) |
| `backend-tests` | `backend/Dockerfile`, target `test` | `test` | Runs the .NET test suite against PostgreSQL |
| `frontend-tests` | `frontend/Dockerfile`, target `test` | `test` | Runs the Vitest suite |

Commands (from `README.md` and `docker-compose.yml`):

```bash
docker compose up --build
docker compose --profile multi up --build
docker compose --profile test run --rm backend-tests
docker compose --profile test run --rm frontend-tests
```

Data lives in the named volume `pgdata`. `docker compose down` keeps it. Only `down -v` removes it.

### Dockerfiles

| File | Stages | Notes |
|------|--------|-------|
| `backend/Dockerfile` | `build` (SDK 10.0), `test`, `publish`, `runtime` (ASP.NET 10.0) | Runtime image runs as a non-root user (`USER $APP_UID`) and listens on port 8080 |
| `frontend/Dockerfile` | `build` (Node 22 Alpine), `test`, `runtime` (nginx 1.29 Alpine) | The build uses `npm ci --ignore-scripts`. nginx serves `dist` with `frontend/nginx.conf`. |

The `backend`, `backend-2` and `frontend` services set `security_opt: no-new-privileges:true`. The `db` service does not.

### Container start-up

- The frontend entry script `frontend/docker/40-runtime-config.sh` writes `config.js` from `API_BASE_URL` and sets the backend origin in the Content-Security-Policy. It runs on every start.
- The backend applies migrations on start (see [08 Crosscutting concepts](08-crosscutting-concepts.md)).

## Hosted: Vercel

`vercel.json` defines one project with two services:

| Service | Root | How it builds or runs | Public path |
|---------|------|------------------------|-------------|
| `frontend` | `frontend` | Vite build with `VITE_API_BASE_URL` set to /api, output `dist` | site root |
| `backend` | `backend` | Container (`backend/Dockerfile`) | /api/* |

The rewrites send requests matching /api/(.*) to the backend and everything else to the frontend, so the browser
calls the API on its own origin. `vercel.json` also sets the Content-Security-Policy, `X-Frame-Options`,
`X-Content-Type-Options` and `Referrer-Policy` headers, and `no-store` on the runtime config file (config.js).

The database is a managed PostgreSQL (Neon, from the Vercel Marketplace). The Vercel project
provides `DATABASE_URL` and `DATABASE_URL_UNPOOLED`.

Deploy steps from `README.md`: `vercel link`, then `vercel deploy --prod` from a local clone.
`.vercelignore` keeps PDFs, `.env*` files, the private and local-only folders, and build output out of the upload.

## Environment variables

Only names and defaults are listed here. Values belong in a local `.env` (not committed), in the
hosting platform's settings, or in the environment. `.env.example` lists the compose settings with
placeholder values.

| Variable | Read by | Default | Purpose |
|----------|---------|---------|---------|
| `HOLD_DURATION_SECONDS` | backend | `600` | Seat hold length in seconds |
| `HOLD_SWEEP_INTERVAL_SECONDS` | backend | `5` | How often the sweeper runs |
| `ConnectionStrings__Default` | backend | from `POSTGRES_*` in compose | Npgsql connection string, used first |
| `DATABASE_URL` | backend | unset | postgres:// URL from a managed database, used when the setting above is absent |
| `DATABASE_URL_UNPOOLED` | backend | unset | Direct connection used for migrations |
| `ConnectionStrings__Migrations` | backend | unset | Optional explicit migration connection |
| `DB_STARTUP_MAX_ATTEMPTS` | backend | `30` | Start-up retries while the database is not ready |
| `CORS_ALLOWED_ORIGINS` | backend | `*` | Allowed origins, comma separated |
| `RATE_LIMIT_WRITES_PER_MINUTE` | backend | `0` (off) | Writes (POST and DELETE) per client IP per minute |
| `PORT` | backend | unset | Listening port when a platform sets it |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | backend (Vercel) | unset | Use the real client IP behind a proxy |
| `ASPNETCORE_HTTP_PORTS` | backend (image) | `8080` | Set in the Dockerfile |
| `ASPNETCORE_ENVIRONMENT` | backend (image) | `Production` | Set in the Dockerfile |
| `API_BASE_URL` | frontend container | http://localhost:8080 | Backend URL written to `config.js` at start |
| `VITE_API_BASE_URL` | frontend build | unset | Backend URL at build time (Vercel uses /api) |
| `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD` | compose `db` and backend | local defaults | Database settings for local use only |
| `FRONTEND_PORT`, `BACKEND_PORT`, `BACKEND_2_PORT` | compose | `3000`, `8080`, `8081` | Host ports |
| `TEST_DB_CONNECTION` | backend tests | local test server | PostgreSQL server used by the tests |

## Not applicable

- Kubernetes or other orchestration: not in the repository.
- Automated deployment pipeline: no CI workflow is in the repository.
