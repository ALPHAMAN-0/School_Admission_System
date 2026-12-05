# 9. Architecture decisions

Each decision has its own record in [`docs/04-adr/`](../04-adr/README.md). The index there is the
authoritative list. The table below repeats it for this section, and every record appears in it.

**Last updated**: 2026-12-06

| ADR | Title | Status | Date |
|-----|-------|--------|------|
| [ADR-0001](../04-adr/0001-use-markdown-architectural-decision-records.md) | Use Markdown Architectural Decision Records | accepted | 2026-12-05 |
| [ADR-0002](../04-adr/0002-serialise-seat-booking-with-postgres-row-lock.md) | Serialise seat booking with a PostgreSQL row lock | accepted | 2026-11-18 |
| [ADR-0003](../04-adr/0003-compute-hold-expiry-on-read.md) | Compute hold expiry on read, with a background sweeper for tidying | accepted | 2026-11-18 |
| [ADR-0004](../04-adr/0004-identify-students-by-birth-registration-number.md) | Identify students by their 17-digit birth registration number, with no login | accepted | 2026-11-18 |
| [ADR-0005](../04-adr/0005-asp-net-core-minimal-api-with-ef-core-and-postgresql.md) | Build the backend with ASP.NET Core minimal APIs, EF Core and PostgreSQL | accepted | 2026-11-18 |
| [ADR-0006](../04-adr/0006-react-vite-spa-served-by-nginx-with-runtime-config.md) | Ship the frontend as a React and Vite single-page app served by nginx, with runtime configuration | accepted | 2026-11-18 |
| [ADR-0007](../04-adr/0007-host-on-vercel-services-with-same-origin-api.md) | Host the public deployment on Vercel services, with the API under the same origin | accepted | 2026-12-04 |

ADR-0001 to ADR-0006 were backfilled from the code. Their dates are the earliest git evidence for each
decision. ADR-0007 was recorded on 2026-12-06 for a decision the code already shows; it was previously
listed only as a hosting risk.

**Evidence:** `docs/04-adr/README.md`, `vercel.json`, `README.md`
