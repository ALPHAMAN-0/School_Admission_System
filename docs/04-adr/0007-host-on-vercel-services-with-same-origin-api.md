---
status: accepted
date: 2026-12-04
decision-makers: project maintainers
---

# Host the public deployment on Vercel services, with the API under the same origin

## Context and Problem Statement

The school admission system must be reachable as one public address for a demo, in addition to the
local Docker Compose stack. The frontend is static files, the backend is a container, and the data
needs a managed PostgreSQL. Idle instances may be paused (ADR-0003). How should the public
deployment be hosted, and how should the browser reach the API?

## Decision Drivers

* One public address for the whole application.
* The browser should not need cross-origin requests when it is hosted.
* The same backend code and container image must run locally and hosted.
* No correctness rule may depend on a process that keeps running (ADR-0003).

## Considered Options

* One Vercel project with two services: the frontend as a static build and the backend as a container, with the API under `/api` on the same origin (chosen)
* Local Docker Compose only (the run mode described in `README.md`)
* Frontend and backend on two separate hosts, with the origins allowed through `CORS_ALLOWED_ORIGINS` (inferred alternative)

## Decision Outcome

Chosen option: "One Vercel project with two services, same origin", because one project serves both
parts under one address, and the browser calls the API on its own origin, so no CORS is needed for
the hosted version (`README.md`, Hosting on Vercel).

The deployment is one Vercel project with two services (`vercel.json`):

* `frontend`: a static Vite build with `VITE_API_BASE_URL=/api`, served at the site root.
* `backend`: the container built from `backend/Dockerfile`, served at `/api/*`.

Rewrites send `/api/(.*)` to the backend and everything else to the frontend. The backend strips the
`/api` path base (`UsePathBase("/api")` in `backend/src/SchoolAdmission.Api/Program.cs`), so the
documented paths (`/classes`, `/holds`, `/me/holds`) work with or without the prefix. The database is a
managed PostgreSQL from the Vercel Marketplace, and the project provides `DATABASE_URL` and
`DATABASE_URL_UNPOOLED`. The backend converts the URL to an Npgsql connection string with at most 20 pooled
connections and short idle lifetimes, and runs migrations on the unpooled connection (`backend/src/SchoolAdmission.Api/Infrastructure/DatabaseConnection.cs`).

### Consequences

* Good, because the whole application has one address, and the hosted browser calls its own origin.
* Good, because the local Compose stack and the hosted services run the same backend code and image.
* Good, because `vercel.json` sets the same security headers that nginx sets locally.
* Bad, because the Vercel services feature is marked Beta in `README.md`.
* Bad, because paused instances restart the backend, and each start runs the migration check again. A
  PostgreSQL advisory lock keeps concurrent starts from migrating twice.
* Bad, because behind the proxy the write rate limit must use the real client address
  (`ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`), and the limit must be set (`RATE_LIMIT_WRITES_PER_MINUTE`),
  because it is off by default.

### Confirmation

`vercel.json` defines the two services and the rewrites. `backend/tests/SchoolAdmission.Api.Tests/ClassApiTests.cs`
(`ApiPrefix_ServesTheSameEndpoints_AndKeepsThePrefixInLocation`) checks the `/api` prefix, and
`backend/tests/SchoolAdmission.Api.Tests/HostingTests.cs` checks the connection-string conversion and the write
rate limit. A reviewer checks that a new hosting target gets its own ADR.

## Pros and Cons of the Options

### One Vercel project with two services, same origin (chosen)

* Good, because one address and no CORS for the hosted browser.
* Good, because the managed database and the container come from the same platform.
* Bad, because the services feature is Beta and the backend depends on the platform's pause behaviour.

### Local Docker Compose only

* Good, because it needs no hosting account and runs the whole stack on one machine.
* Bad, because it is not reachable as a public address. It stays the local run mode.

### Two separate hosts with CORS

* Good, because each part can be hosted and scaled on its own.
* Bad, because the browser makes cross-origin calls, so the allowed origins must be configured
  (`CORS_ALLOWED_ORIGINS`) and the two hosts must be kept in step.
* The repository supports this through `CORS_ALLOWED_ORIGINS`, but does not describe it as a chosen option. (inferred)

## More Information

Recorded on 2026-12-06 from the code, as a decision the code shows that no earlier record covered. The
date is the earliest git evidence: `vercel.json` was first added on 2026-12-04. Evidence: `vercel.json`,
`README.md` (Hosting on Vercel), `backend/src/SchoolAdmission.Api/Program.cs`,
`backend/src/SchoolAdmission.Api/Infrastructure/DatabaseConnection.cs`, `.vercelignore`. The original
reasoning was not recorded in the repository; points marked (inferred) are reconstructed. Related:
[ADR-0003](0003-compute-hold-expiry-on-read.md), [ADR-0006](0006-react-vite-spa-served-by-nginx-with-runtime-config.md).
