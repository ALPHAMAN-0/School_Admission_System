# School Admission System: documentation

The School Admission System is a small web application for a school's admissions. Students and
guardians apply for a seat in a class, pay the simulated fee or cancel, and the admin creates classes.
The Web App is React and Vite, the API Server is ASP.NET Core on .NET 10, and the data is in PostgreSQL 17.

## The five pillars

| # | Pillar | What it answers | Start here |
|---|--------|-----------------|------------|
| 1 | Docs as Code | How these docs are written, reviewed and kept current | [01-docs-as-code](01-docs-as-code/README.md) |
| 2 | arc42 | The whole architecture, in 12 standard sections | [02-arc42](02-arc42/README.md) |
| 3 | C4 model | Architecture diagrams: context → containers → components → code, and deployment | [03-c4-model](03-c4-model/README.md) |
| 4 | ADR (MADR) | Why each significant technical decision was made | [04-adr](04-adr/README.md) |
| 5 | RTM | Requirement → design → code → test, and the gaps | [05-rtm](05-rtm/README.md) |

## Where to start

| You are… | Read |
|----------|------|
| New to the project | [arc42 §1 Introduction](02-arc42/01-introduction-and-goals.md), then [C4 Level 1](03-c4-model/01-system-context.md) and [Level 2](03-c4-model/02-container.md) |
| About to change the code | [Docs as Code guide](01-docs-as-code/README.md) and [ADR index](04-adr/README.md) |
| Reviewing or testing | [Traceability matrix](05-rtm/README.md) |
| Running or deploying it | [arc42 §7 Deployment view](02-arc42/07-deployment-view.md) and [C4 deployment view](03-c4-model/05-deployment.md) |

## Other documentation

The project's own notes sit outside this folder, next to the code:

- [`README.md`](../README.md): what the project is, how to run it, the API table and the tests.
- [`ASSUMPTIONS.md`](../ASSUMPTIONS.md): the choices made where the brief was open.
- [`AI_USAGE.md`](../AI_USAGE.md): how AI tools were used to write the code and these documents.

## Status

| Generated | Commit | Scope |
|-----------|--------|-------|
| 2026-12-06 | `d5780fb` | Whole repository. The 2026-12-05 layout (arc42 in `architecture/`, ADRs in `adr/`, RTM in `requirements/`) migrated to the five pillars and re-checked against the code. Adds the C4 model, ADR-0007 and two RTM rows (FR-20, NFR-11). |
| 2026-12-05 | `d5780fb` | Whole repository. First version: arc42, six backfilled ADRs and the RTM. |
