---
status: accepted
date: 2026-11-18
decision-makers: project maintainers
---

# Identify students by their 17-digit birth registration number, with no login

## Context and Problem Statement

Guardians and students use the application to apply for a class. The design notes say there is no
login (`ASSUMPTIONS.md`). Each student has a 17-digit birth registration number, which the
application uses as the student's identity. The number is personal data. How does the application
know which student a request acts for, without accounts?

## Decision Drivers

* No account setup for guardians and students.
* No login is in scope (`ASSUMPTIONS.md`).
* Hold IDs must not reveal or depend on the student number.

## Considered Options

* The student's 17-digit number sent in the `X-Student-Id` header, with no login (chosen)
* Accounts with a password or one-time-code login
* Signed tokens issued after a lookup of the number

## Decision Outcome

Chosen option: "The 17-digit number in the `X-Student-Id` header, with no login", because it needs no
account setup and the design notes put login out of scope.

The client sends the student's number in the `X-Student-Id` header. The backend accepts exactly
17 ASCII digits (`backend/src/SchoolAdmission.Api/Infrastructure/StudentIdentity.cs`) and
stores it in `holds.student_id`, which has a check constraint for the same format. The browser
keeps the number in `localStorage` so the student's applications survive a reload.

### Consequences

* Good, because it is simple to use; there is no account setup.
* Good, because hold IDs are random (96 random bits, per `ASSUMPTIONS.md`), so `GET /holds/{holdId}`
  needs no student header and does not reveal the student number.
* Bad, because anyone who knows a number can act for that student: apply, confirm or cancel.
* Bad, because the number is stored in plain text in the database and in the browser.
* Neutral, because personal data exposure is the main privacy risk if the database or a browser is
  shared. Treat this as the main privacy risk before any real use.

### Confirmation

`backend/tests/SchoolAdmission.Api.Tests/HoldApiTests.cs` checks that a missing or malformed header
gives `400`, and `frontend/src/App.test.tsx` checks that a tampered stored number is ignored. The
format check lives only in `StudentIdentity.cs`, and every endpoint that needs a student calls it.

## Pros and Cons of the Options

### The 17-digit number in a header, with no login (chosen)

* Good, because there is nothing to register or recover.
* Bad, because the header is not proof of identity.

### Accounts with a password or one-time-code login

* Good, because the caller is proven to be the student.
* Bad, because it needs user storage, password handling and account recovery.
* Out of scope for the design notes (`ASSUMPTIONS.md`). (inferred on the reasons)

### Signed tokens issued after a lookup

* Good, because callers cannot simply send any number.
* Bad, because it still needs a trusted lookup of the number, which the repository does not have.
* No such lookup exists in the code. (inferred)

## More Information

Backfilled on 2026-12-05 from the code and converted to MADR on 2026-12-06. Evidence:
`backend/src/SchoolAdmission.Api/Infrastructure/StudentIdentity.cs`,
`backend/src/SchoolAdmission.Api/Data/AdmissionDbContext.cs`, `frontend/src/hooks/useStudentId.ts`,
`ASSUMPTIONS.md`. The date is the earliest git evidence: the identity file was first added on
2026-11-18. The original reasoning was not recorded; points marked (inferred) are reconstructed.
Risk R-01 and R-03 in [arc42 section 11](../02-arc42/11-risks-and-technical-debt.md) follow from this decision.
