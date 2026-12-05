# 4. Solution strategy

**Last updated**: 2026-12-05

The solution is small. Each key choice below links to the decision record that explains it.

| Goal | Strategy | Decision record |
|------|----------|-----------------|
| No overbooking, even with several backend processes | Lock the class row with `SELECT ... FOR UPDATE` inside a transaction, then count and insert. The database enforces the lock. | [ADR-0002](../adr/0002-serialise-seat-booking-with-postgres-row-lock.md) |
| Seats come back automatically | Compare `expiresAt` with the server time on every read. A background sweeper only tidies stored status. | [ADR-0003](../adr/0003-compute-hold-expiry-on-read.md) |
| Identify students without a login | Use the 17-digit birth registration number in the `X-Student-Id` header. | [ADR-0004](../adr/0004-identify-students-by-birth-registration-number.md) |
| Simple, typed backend | ASP.NET Core minimal APIs, EF Core and PostgreSQL on .NET 10. | [ADR-0005](../adr/0005-asp-net-core-minimal-api-with-ef-core-and-postgresql.md) |
| Simple UI that works behind any host | React and Vite single-page app, served by nginx, configured at container start. Polling for live data. | [ADR-0006](../adr/0006-react-vite-spa-served-by-nginx-with-runtime-config.md) |
| Clear errors | Every expected failure is an `ApiError` with an HTTP status and a stable `code`. Unexpected exceptions become a generic 500 with no details. | None. The rule is described in `ASSUMPTIONS.md` (Errors) and in this section. |
| Same code on local and hosted runs | One set of endpoints. The /api prefix is stripped when the app is hosted under it. | None. Shown in [06 Runtime view](06-runtime-view.md) and [07 Deployment view](07-deployment-view.md). |

## Structure

- One backend project with a clear split between endpoints, the service with all rules, domain
  types, data access, and infrastructure.
- One frontend project with pages, hooks, an API client and small components.
- Tests live next to each project. The backend tests are integration tests against a real database.

For the building blocks see [05 Building block view](05-building-block-view.md).
