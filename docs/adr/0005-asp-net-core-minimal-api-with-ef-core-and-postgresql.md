# ADR-0005: Build the backend with ASP.NET Core minimal APIs, EF Core and PostgreSQL

**Date**: 2026-11-17
**Status**: accepted
**Deciders**: repository maintainers
**Backfilled**: yes, reconstructed from the code on 2026-12-05. The date is the timestamp in the earliest EF Core migration file name (`backend/src/SchoolAdmission.Api/Data/Migrations/20261117180951_InitialSchema.cs`), which is the earliest evidence of this choice.

## Context

The system needs a small JSON API, strict rules on seat counts, and row-level locks. The
tests must run against real PostgreSQL because the rules rely on locks and partial unique
indexes (`backend/tests/SchoolAdmission.Api.Tests/Infrastructure/TestDatabase.cs`).

## Decision

The backend is an ASP.NET Core minimal API on .NET 10 (`backend/src/SchoolAdmission.Api/SchoolAdmission.Api.csproj`).
It uses EF Core 10 with the Npgsql provider, and PostgreSQL 17 is the database. Raw SQL with
`FOR UPDATE` is used where the lock must be explicit.

## Alternatives Considered

### Alternative 1: Node.js with an ORM such as Prisma or TypeORM (inferred)
- **Pros**: Same language as the frontend.
- **Cons**: Locking and raw SQL need careful handling in every ORM.
- **Why not**: The repository does not discuss this. Not chosen in code. (inferred)

### Alternative 2: SQLite or an in-memory database for the tests and production (inferred)
- **Pros**: No server to run.
- **Cons**: Row-level locks and partial unique indexes behave differently, and two processes cannot share an in-memory store.
- **Why not**: The test database comment says tests run on real PostgreSQL, not an in-memory fake, and the concurrency rule needs a shared server (see ADR-0002).

### Alternative 3: MVC controllers instead of minimal APIs (inferred)
- **Pros**: More familiar structure for large APIs.
- **Cons**: More files for eight endpoints.
- **Why not**: The eight endpoints fit in two endpoint files. (inferred)

## Consequences

### Positive
- Strong typing for the contract. Problem details (RFC 9457) are built in.
- EF Core migrations run at startup, under a PostgreSQL advisory lock.

### Negative
- Raw SQL is used in some places, so some database logic sits outside the model.

### Risks
- Package versions must stay together (EF Core and Npgsql were pinned to 10.0.x). A mismatch breaks restore.
