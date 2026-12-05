# 3. Context and scope

**Last updated**: 2026-12-05

## Business context

| Partner | Input to the system | Output from the system |
|---------|---------------------|------------------------|
| School admin | Class name and number of seats | Class list with seat counts |
| Guardian or student | 17-digit birth registration number, class choice, pay or cancel action | Application status, countdown, list of own applications |

Both groups use the same web page. There is no separate admin login.

## Technical context

| External system | Direction | Purpose | Interface |
|-----------------|-----------|---------|-----------|
| Web browser | Both | Runs the React app | HTTP, JSON |
| PostgreSQL | Backend to database | Stores classes and holds | Npgsql over TCP. Local: the `db` service. Vercel: a managed database such as Neon. |
| Vercel platform | Hosts the deployment | Serves the frontend and runs the backend container | Vercel services and rewrites in `vercel.json` |
| Docker | Builds and runs the stack | Local deployment | `docker-compose.yml` |

The simulated payment has no external system.

```mermaid
flowchart LR
    admin["School admin"]
    guardian["Guardian or student"]
    browser["Web browser with React app"]
    api["School Admission API"]
    db[("PostgreSQL")]
    vercel["Vercel platform"]

    admin --> browser
    guardian --> browser
    browser -->|"HTTP JSON with X-Student-Id header"| api
    api -->|"SQL with row locks"| db
    vercel -->|"serves frontend and routes /api"| browser
    vercel -->|"runs backend container"| api
```

## Scope

In scope: class management, seat holds, expiry, confirmation, cancellation, student listing, the
browser UI, and the local and Vercel deployments.

Out of scope (per `ASSUMPTIONS.md` and `README.md`): real payment, refunds, admin login, student
accounts, email or SMS notification, and reporting.

## Related documents

- Building blocks: [05 Building block view](05-building-block-view.md)
- Interfaces: the API table in `README.md`
