# Architecture (arc42)

**Last updated**: 2026-12-05

The School Admission System is a small web application. Seats in each school class are first come,
first served. A student's application holds a seat for a limited time, and paying the fee in time
confirms it. A React single-page app talks to a C# ASP.NET Core API, which keeps classes and holds in
PostgreSQL. Seat counts are protected by a database row lock, so the API never sells more seats than
a class has, even when several backend processes run. Seats are released automatically when the hold
time passes. The system runs with Docker Compose locally and on Vercel.

## Sections

1. [Introduction and goals](01-introduction-and-goals.md)
2. [Architecture constraints](02-architecture-constraints.md)
3. [Context and scope](03-context-and-scope.md)
4. [Solution strategy](04-solution-strategy.md)
5. [Building block view](05-building-block-view.md)
6. [Runtime view](06-runtime-view.md)
7. [Deployment view](07-deployment-view.md)
8. [Crosscutting concepts](08-crosscutting-concepts.md)
9. [Architecture decisions](09-architecture-decisions.md)
10. [Quality requirements](10-quality-requirements.md)
11. [Risks and technical debt](11-risks-and-technical-debt.md)
12. [Glossary](12-glossary.md)

Decision records are in [../adr/](../adr/README.md). Requirements are traced in
[../requirements/traceability-matrix.md](../requirements/traceability-matrix.md).
