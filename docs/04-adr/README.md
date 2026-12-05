# Architecture Decision Records

This folder records the significant technical decisions of the School Admission System in the
[MADR](https://adr.github.io/madr/) format: one file per decision, numbered, never deleted. Each
record gives the context, the options considered, the choice and its consequences. An accepted
record is never rewritten; a new record supersedes it. The template is [template.md](template.md).
Decisions are also listed in [arc42 section 9](../02-arc42/09-architecture-decisions.md).

| ADR | Title | Status | Date |
|-----|-------|--------|------|
| [0001](0001-use-markdown-architectural-decision-records.md) | Use Markdown Architectural Decision Records | accepted | 2026-12-05 |
| [0002](0002-serialise-seat-booking-with-postgres-row-lock.md) | Serialise seat booking with a PostgreSQL row lock | accepted | 2026-11-18 |
| [0003](0003-compute-hold-expiry-on-read.md) | Compute hold expiry on read, with a background sweeper for tidying | accepted | 2026-11-18 |
| [0004](0004-identify-students-by-birth-registration-number.md) | Identify students by their 17-digit birth registration number, with no login | accepted | 2026-11-18 |
| [0005](0005-asp-net-core-minimal-api-with-ef-core-and-postgresql.md) | Build the backend with ASP.NET Core minimal APIs, EF Core and PostgreSQL | accepted | 2026-11-18 |
| [0006](0006-react-vite-spa-served-by-nginx-with-runtime-config.md) | Ship the frontend as a React and Vite single-page app served by nginx, with runtime configuration | accepted | 2026-11-18 |
| [0007](0007-host-on-vercel-services-with-same-origin-api.md) | Host the public deployment on Vercel services, with the API under the same origin | accepted | 2026-12-04 |

Records 0001 to 0006 were backfilled from the code on 2026-12-05 and converted to MADR on
2026-12-06. Each one's date is the earliest git evidence for its decision. Record 0007 was
written on 2026-12-06 for a decision the code already shows.

## Adding a decision

1. Copy [template.md](template.md) to the next free number: `NNNN-short-title.md`. Never reuse a number.
2. Fill it in with `status: proposed`, and include it in the same commit (or pull request) as the code change.
3. Set `status: accepted` once the change is in, and add a row to this table and a link in
   [arc42 section 9](../02-arc42/09-architecture-decisions.md).
4. To change an accepted decision, write a new ADR and set the old one's status to
   `superseded by ADR-NNNN`. Do not edit the old ADR's content.
