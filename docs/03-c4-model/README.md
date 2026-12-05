# C4 model: architecture diagrams at four zoom levels

The C4 model shows the architecture as a set of maps that zoom in level by level, from the whole
system down to classes. These pages draw the School Admission System at each level, plus the
deployment. Every other pillar of this documentation uses the same names as these pages.

| Level | Page | Shows | Audience |
|-------|------|-------|----------|
| 1 | [01-system-context.md](01-system-context.md) | The system as one box, its users, and the external systems it talks to | Everyone |
| 2 | [02-container.md](02-container.md) | The Web App, the API Server and the Database, and how they talk | Technical people |
| 3 | [03-component.md](03-component.md) | The main parts inside the API Server and the Web App | Developers |
| 4 | [04-code.md](04-code.md) | The core domain model: seat classes and holds | Developers |
| + | [05-deployment.md](05-deployment.md) | Where the containers run: Docker Compose locally, Vercel and a managed database when hosted | Developers, operators |

## Legend

The colours follow the C4 convention. Person is dark blue, software system is blue, container is
lighter blue, component is pale blue, external system is grey.

```mermaid
flowchart LR
    p(["<b>Person</b>"])
    s["<b>Software system</b><br/>this one"]
    c["<b>Container</b>"]
    k["<b>Component</b>"]
    x["<b>External system</b>"]
    d[("<b>Data store</b>")]
    classDef c4person fill:#08427b,stroke:#052e56,color:#ffffff
    classDef c4system fill:#1168bd,stroke:#0b4884,color:#ffffff
    classDef c4container fill:#438dd5,stroke:#2e6295,color:#ffffff
    classDef c4component fill:#85bbf0,stroke:#5d82a8,color:#000000
    classDef c4external fill:#999999,stroke:#6b6b6b,color:#ffffff
    class p c4person
    class s c4system
    class c,d c4container
    class k c4component
    class x c4external
```

Notation rules used on every page:

1. Every element shows its name, its type in brackets, its technology (containers and components) and a one-line responsibility.
2. Every arrow points one way and has a label: a verb phrase and, where it is a network or data call, the protocol.
3. Every diagram has a heading that says its level and scope.
4. A diagram has at most about 15 to 20 elements. Larger areas are split.
5. Names are the same on every level and in arc42, the ADRs and the RTM.
6. Only what exists. Each element and arrow is backed by code or configuration.

## Names used across the documentation

| Name | Type | Meaning |
|------|------|---------|
| School admin | Person | Staff who create classes and see seat counts (the Admin role) |
| Guardian or student | Person | Applies for a seat, pays the fee or cancels, and sees their applications |
| School Admission System | Software system | The whole system in this repository |
| Web App | Container | The React single-page app, served as static files by nginx |
| API Server | Container | The ASP.NET Core minimal API, with the hold expiry sweeper inside it |
| Database | Container (data store) | PostgreSQL 17 with classes and holds |
| Managed PostgreSQL | Deployment node | The hosted PostgreSQL used on Vercel (Neon, from the Vercel Marketplace) |
| Vercel platform | Deployment node | Hosts the Web App and the API Server container when the system is deployed publicly |

Components inside the API Server: Host Pipeline, Class Endpoints, Hold Endpoints, Admission Service,
Admission DbContext, Exception Handler, Database Initializer, Hold Expiry Sweeper. Components inside
the Web App: App Shell, Pages, Polling Queries, Student ID Store, API Client, Runtime Config.

There are no external systems called at run time. Payment is simulated (`ASSUMPTIONS.md`), so no
payment provider appears.

**Evidence:** `README.md`, `ASSUMPTIONS.md`, `docker-compose.yml`, `vercel.json`
