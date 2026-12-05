# 2. Architecture constraints

**Last updated**: 2026-12-05

## Technical constraints

| Constraint | Detail | Source |
|------------|--------|--------|
| Backend language and runtime | C# on .NET 10 (`net10.0`) | `backend/src/SchoolAdmission.Api/SchoolAdmission.Api.csproj` |
| Database | PostgreSQL 17 (`postgres:17-alpine` in compose). Tests run on a real PostgreSQL server. | `docker-compose.yml`, `README.md` |
| Frontend language and build | TypeScript with React 19, built by Vite | `frontend/package.json` |
| Container images | .NET SDK and ASP.NET runtime images for the backend; Node 22 for the build and nginx 1.29 for the frontend | `backend/Dockerfile`, `frontend/Dockerfile` |
| Run environment | Docker only for local use. Vercel for the public deployment. | `README.md`, `vercel.json` |
| Hosting platform limits | Idle instances can be paused, so no correctness rule may depend on a timer in one process | `README.md`, [ADR-0003](../adr/0003-compute-hold-expiry-on-read.md) |
| Request size | Request bodies are limited to 16 KB | `backend/src/SchoolAdmission.Api/Program.cs` |
| Vercel services | The Vercel services feature is marked Beta in `README.md` | `README.md` |
| Concurrency | More than one backend process may share one database | `README.md`, [ADR-0002](../adr/0002-serialise-seat-booking-with-postgres-row-lock.md) |

## Organisational constraints

| Constraint | Detail | Source |
|------------|--------|--------|
| No login | The design has no admin or student login. The student is identified by a header (see [ADR-0004](../adr/0004-identify-students-by-birth-registration-number.md)). | `ASSUMPTIONS.md` |
| Payment is simulated | Pressing pay counts as a successful payment. No payment provider is used. | `ASSUMPTIONS.md` |
| Refunds out of scope | A confirmed admission cannot be cancelled. | `ASSUMPTIONS.md` |
| AI-assisted work | Most of the code and these documents were written with an AI coding tool and reviewed by reviewer agents. | `AI_USAGE.md` |
| Language of the UI | The UI text is Bengali, with statuses shown in Bengali and English. | `ASSUMPTIONS.md`, `frontend/src/App.tsx` |

## Conventions

- API errors use RFC 9457 problem details (application/problem+json) with a stable `code` field.
- Field names in the JSON contract are camel case (for example `holdId`, `expiresAt`).
- Configuration comes from environment variables. Names are listed in [07 Deployment view](07-deployment-view.md).
- Times are UTC and come from the API server clock.
- Source files use the layout `Endpoints`, `Services`, `Domain`, `Data` and `Infrastructure` in the backend.
- Editor settings are in `.editorconfig`.
