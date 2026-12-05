---
status: accepted
date: 2026-11-18
decision-makers: project maintainers
---

# Build the backend with ASP.NET Core minimal APIs, EF Core and PostgreSQL

## Context and Problem Statement

The system needs a small JSON API, strict rules on seat counts, and row-level locks. The
tests must run against real PostgreSQL because the rules rely on locks and partial unique
indexes (`backend/tests/SchoolAdmission.Api.Tests/Infrastructure/TestDatabase.cs`). Which
framework and database should the backend use?

## Decision Drivers

* A strongly typed JSON contract with standard error responses.
* Locks and partial unique indexes must behave as in production.
* Few endpoints, so the framework should not add ceremony.

## Considered Options

* ASP.NET Core minimal APIs with EF Core and PostgreSQL on .NET 10 (chosen)
* Node.js with an ORM such as Prisma or TypeORM
* SQLite or an in-memory database for the tests and production
* MVC controllers instead of minimal APIs

## Decision Outcome

Chosen option: "ASP.NET Core minimal APIs with EF Core and PostgreSQL", because strong typing and
built-in problem details fit the contract, and PostgreSQL gives the row locks and partial unique
indexes that ADR-0002 relies on.

The backend is an ASP.NET Core minimal API on .NET 10 (`backend/src/SchoolAdmission.Api/SchoolAdmission.Api.csproj`).
It uses EF Core 10 with the Npgsql provider (EF Core 10.0.15 and Npgsql 10.0.3 are pinned in the
project file), and PostgreSQL 17 is the database. Raw SQL with `FOR UPDATE` is used where the lock
must be explicit.

### Consequences

* Good, because the contract is strongly typed, and problem details (RFC 9457) are built in.
* Good, because EF Core migrations run at startup, under a PostgreSQL advisory lock.
* Bad, because raw SQL is used in some places, so some database logic sits outside the model.
* Neutral, because package versions must stay together (EF Core and Npgsql were pinned to 10.0.x).
  A mismatch breaks restore.

### Confirmation

The project file pins the package versions and the test project runs against PostgreSQL
(`TestDatabase.cs`). Raw locking SQL is in `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs`
and `backend/src/SchoolAdmission.Api/Services/HoldExpirySweeper.cs`.

## Pros and Cons of the Options

### ASP.NET Core minimal APIs with EF Core and PostgreSQL (chosen)

* Good, because it is typed, has built-in problem details, and runs the same SQL in tests and production.
* Bad, because raw SQL sits next to the model in some places.

### Node.js with an ORM such as Prisma or TypeORM (inferred)

* Good, because it uses the same language as the frontend.
* Bad, because locking and raw SQL need careful handling in every ORM.
* Not chosen in code, and the repository does not discuss it. (inferred)

### SQLite or an in-memory database

* Good, because no server is needed to run.
* Bad, because row-level locks and partial unique indexes behave differently, and two processes cannot
  share an in-memory store.
* The test database comment says tests run on real PostgreSQL, not an in-memory fake. (inferred on the reasons)

### MVC controllers instead of minimal APIs

* Good, because it is a familiar structure for large APIs.
* Bad, because it means more files for eight endpoints.
* The eight endpoints fit in two endpoint files. (inferred)

## More Information

Backfilled on 2026-12-05 from the code and converted to MADR on 2026-12-06. Evidence:
`backend/src/SchoolAdmission.Api/SchoolAdmission.Api.csproj`, `backend/src/SchoolAdmission.Api/Program.cs`,
`backend/src/SchoolAdmission.Api/Data/Migrations/`, `backend/tests/SchoolAdmission.Api.Tests/Infrastructure/TestDatabase.cs`.
The first EF Core migration file carries the timestamp 2026-11-17 in its name. That name was generated
when the migration was created; the earliest git commit that contains the project is dated 2026-11-18,
so the date above is 2026-11-18. The original reasoning was not recorded; points marked (inferred) are
reconstructed. Related: [ADR-0002](0002-serialise-seat-booking-with-postgres-row-lock.md).
