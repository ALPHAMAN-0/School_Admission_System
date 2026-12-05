# ADR-0004: Identify students by their 17-digit birth registration number, with no login

**Date**: unknown
**Status**: accepted
**Deciders**: repository maintainers
**Backfilled**: yes, reconstructed from the code on 2026-12-05. The original decision date is unknown.

## Context

Guardians and students use the application to apply for a class. The design notes say there is no
login (`ASSUMPTIONS.md`). Each student has a 17-digit birth registration number, which the
application uses as the student's identity. The number is personal data.

## Decision

The client sends the student's number in the `X-Student-Id` header. The backend accepts exactly
17 ASCII digits (`backend/src/SchoolAdmission.Api/Infrastructure/StudentIdentity.cs`) and
stores it in `holds.student_id`, which has a check constraint for the same format. The browser
keeps the number in `localStorage` so the student's applications survive a reload.

## Alternatives Considered

### Alternative 1: Accounts with a password or OTP login
- **Pros**: Proves that the caller is the student.
- **Cons**: Needs user storage, password handling and account recovery.
- **Why not**: Out of scope for the design notes (`ASSUMPTIONS.md`). (inferred on the reasons)

### Alternative 2: Signed tokens issued after a lookup
- **Pros**: Callers cannot simply send any number.
- **Cons**: Still needs a trusted lookup of the number, which the repository does not have.
- **Why not**: No such lookup exists in the code. (inferred)

## Consequences

### Positive
- Simple to use; no account setup.
- Hold IDs are random (96 random bits, per `ASSUMPTIONS.md`), so GET /holds/{holdId} needs no student header and does not reveal the student number.

### Negative
- Anyone who knows a number can act for that student: apply, confirm or cancel.
- The number is stored in plain text in the database and in the browser.

### Risks
- Personal data exposure if the database or a browser is shared. Treat this as the main privacy risk before any real use.
