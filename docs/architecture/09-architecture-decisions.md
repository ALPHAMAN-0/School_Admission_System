# 9. Architecture decisions

**Last updated**: 2026-12-05

Each decision has its own record in [`docs/adr/`](../adr/README.md). The index there is the
authoritative list. The table below repeats it for this section.

| ADR | Title | Status | Date |
|-----|-------|--------|------|
| [ADR-0001](../adr/0001-record-architecture-decisions.md) | Record architecture decisions | accepted | 2026-12-05 |
| [ADR-0002](../adr/0002-serialise-seat-booking-with-postgres-row-lock.md) | Serialise seat booking with a PostgreSQL row lock | accepted | unknown |
| [ADR-0003](../adr/0003-compute-hold-expiry-on-read.md) | Compute hold expiry on read, with a background sweeper for tidying | accepted | unknown |
| [ADR-0004](../adr/0004-identify-students-by-birth-registration-number.md) | Identify students by their 17-digit birth registration number, with no login | accepted | unknown |
| [ADR-0005](../adr/0005-asp-net-core-minimal-api-with-ef-core-and-postgresql.md) | Build the backend with ASP.NET Core minimal APIs, EF Core and PostgreSQL | accepted | 2026-11-17 |
| [ADR-0006](../adr/0006-react-vite-spa-served-by-nginx-with-runtime-config.md) | Ship the frontend as a React and Vite single-page app served by nginx, with runtime configuration | accepted | unknown |

Decisions that are not yet recorded as ADRs (for example the choice of Vercel services as the
hosting model) are listed in [11 Risks and technical debt](11-risks-and-technical-debt.md) when they
carry a risk.
