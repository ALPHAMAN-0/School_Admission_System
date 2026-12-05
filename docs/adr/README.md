# Architecture Decision Records

Each ADR records one architecture decision: the context, the choice, the alternatives and the
consequences. Files are numbered in order. An accepted ADR is never rewritten; a new ADR
supersedes it. The format is in [template.md](template.md). Decisions are listed in
[arc42 section 9](../architecture/09-architecture-decisions.md).

| ADR | Title | Status | Date |
|-----|-------|--------|------|
| [0001](0001-record-architecture-decisions.md) | Record architecture decisions | accepted | 2026-12-05 |
| [0002](0002-serialise-seat-booking-with-postgres-row-lock.md) | Serialise seat booking with a PostgreSQL row lock | accepted | unknown |
| [0003](0003-compute-hold-expiry-on-read.md) | Compute hold expiry on read, with a background sweeper for tidying | accepted | unknown |
| [0004](0004-identify-students-by-birth-registration-number.md) | Identify students by their 17-digit birth registration number, with no login | accepted | unknown |
| [0005](0005-asp-net-core-minimal-api-with-ef-core-and-postgresql.md) | Build the backend with ASP.NET Core minimal APIs, EF Core and PostgreSQL | accepted | 2026-11-17 |
| [0006](0006-react-vite-spa-served-by-nginx-with-runtime-config.md) | Ship the frontend as a React and Vite single-page app served by nginx, with runtime configuration | accepted | unknown |

All six records are backfilled from the code on 2026-12-05 (see the Backfilled line in each).
