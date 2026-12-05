# 2. arc42: the whole architecture

The School Admission System is a small web application. Seats in each school class are first come,
first served. A student's application holds a seat for a limited time, and paying the fee in time
confirms it. A React single-page app (the Web App) talks to a C# ASP.NET Core API (the API Server), which
keeps classes and holds in PostgreSQL (the Database). Seat counts are protected by a database row lock, so
the API never sells more seats than a class has, even when several backend processes run. Seats are
released automatically when the hold time passes. The system runs with Docker Compose locally and on
Vercel.

**Last updated**: 2026-12-06

## Sections

| § | Section | Summary for this project |
|---|---------|--------------------------|
| 1 | [Introduction and goals](01-introduction-and-goals.md) | What the system does, its key features, its four quality goals and its stakeholder roles |
| 2 | [Architecture constraints](02-architecture-constraints.md) | Fixed technology choices (.NET 10, PostgreSQL 17, React 19), no login, simulated payment, conventions |
| 3 | [Context and scope](03-context-and-scope.md) | Who uses the system, the interfaces it has, and what is in and out of scope |
| 4 | [Solution strategy](04-solution-strategy.md) | How each quality goal is met, and which ADR records each choice |
| 5 | [Building block view](05-building-block-view.md) | The Web App, the API Server and their parts, with their source paths |
| 6 | [Runtime view](06-runtime-view.md) | Four scenarios: applying, paying, expiry, and the live class list |
| 7 | [Deployment view](07-deployment-view.md) | Local Docker Compose and hosted Vercel, the Dockerfiles, and every environment variable |
| 8 | [Crosscutting concepts](08-crosscutting-concepts.md) | Identity, validation, errors, persistence, time, configuration, security headers, polling |
| 9 | [Architecture decisions](09-architecture-decisions.md) | The list of ADRs, with status and date |
| 10 | [Quality requirements](10-quality-requirements.md) | The quality tree and seven quality scenarios, each tied to tests or configuration |
| 11 | [Risks and technical debt](11-risks-and-technical-debt.md) | Thirteen risks found in the code, configuration and design notes, most severe first |
| 12 | [Glossary](12-glossary.md) | Domain terms and the acronyms used in these documents |

## Quick tour

For a ten-minute overview, read [section 1](01-introduction-and-goals.md), [section 3](03-context-and-scope.md),
[section 4](04-solution-strategy.md) and [section 5](05-building-block-view.md). For the pictures, read the
[C4 model](../03-c4-model/README.md), starting with [Level 2](../03-c4-model/02-container.md).

Decision records are in [../04-adr/](../04-adr/README.md). Requirements are traced in
[../05-rtm/README.md](../05-rtm/README.md).

**Evidence:** `README.md`, `ASSUMPTIONS.md`, `backend/src/SchoolAdmission.Api/Program.cs`, `frontend/src/App.tsx`
