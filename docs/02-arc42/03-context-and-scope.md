# 3. Context and scope

This section says who uses the system, which external things it talks to, and where the system
stops. The pictures are in the C4 model: [Level 1](../03-c4-model/01-system-context.md) for the
system and its users, and [Level 2](../03-c4-model/02-container.md) for its containers.

**Last updated**: 2026-12-06

## Business context

| Partner | Input to the system | Output from the system |
|---------|---------------------|------------------------|
| School admin | Class name and number of seats | Class list with seat counts |
| Guardian or student | 17-digit birth registration number, class choice, pay or cancel action | Application status, countdown, list of own applications |

Both groups use the same web page. There is no separate admin login.

## Technical context

| External system or interface | Direction | Purpose | Interface |
|------------------------------|-----------|---------|-----------|
| Web browser | Both | Runs the Web App | HTTP, JSON |
| Database (PostgreSQL) | Backend to database | Stores classes and holds | Npgsql over TCP. Local: the `db` service. Vercel: a managed database such as Neon. |
| Vercel platform | Hosts the deployment | Serves the Web App and runs the API Server container | Vercel services and rewrites in `vercel.json` |
| Docker | Builds and runs the stack | Local deployment | `docker-compose.yml` |

The simulated payment has no external system.

The system's interfaces are the eight endpoints in the API table of `README.md`, all JSON. Every
student request carries the `X-Student-Id` header. Endpoint routes are also summarised in
[section 5](05-building-block-view.md#level-2-api-server).

Context diagram: [C4 Level 1: System Context](../03-c4-model/01-system-context.md).
Container diagram: [C4 Level 2: Container](../03-c4-model/02-container.md).

## Scope

In scope: class management, seat holds, expiry, confirmation, cancellation, student listing, the
browser UI, and the local and Vercel deployments.

Out of scope (per `ASSUMPTIONS.md` and `README.md`): real payment, refunds, admin login, student
accounts, email or SMS notification, and reporting.

## Related documents

- Building blocks: [05 Building block view](05-building-block-view.md)
- Interfaces: the API table in `README.md`

**Evidence:** `README.md`, `ASSUMPTIONS.md`, `docker-compose.yml`, `vercel.json`, `frontend/src/api/client.ts`
