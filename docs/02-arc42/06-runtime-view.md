# 6. Runtime view

This section shows how the parts work together in four scenarios: applying for a seat, paying in
time, a hold expiring while the student watches, and the class list refreshing. Each scenario follows the
code in `AdmissionService` and the endpoint files. The participant names are the C4 names.

**Last updated**: 2026-12-06

## Scenario 1: a student applies for a seat

The last check decides whether a seat is free. The lock makes the check and the insert one step
for every other application to the same class.

```mermaid
sequenceDiagram
    participant UI as Web App
    participant EP as Class Endpoints
    participant SV as Admission Service
    participant DB as Database

    UI->>EP: POST /classes/ID/holds with X-Student-Id header
    EP->>EP: check the 17-digit student ID
    EP->>SV: CreateHoldAsync
    SV->>DB: BEGIN then SELECT class row FOR UPDATE
    SV->>DB: expire stale HELD rows of this class
    SV->>DB: look for an active application of this student
    alt already applied
        SV-->>UI: 409 ALREADY_APPLIED with holdId
    else seat count full
        SV->>DB: count HELD and CONFIRMED
        SV-->>UI: 409 NO_SEATS_AVAILABLE
    else free seat
        SV->>DB: insert hold with expiresAt
        SV->>DB: COMMIT
        SV-->>UI: 201 with holdId, status HELD and expiresAt
    end
```

Notes:

- The header check runs before the service call (`StudentIdentity.Parse`). A missing or bad header gives `400`.
- The response is `201 Created` with a `Location` header that includes the path base.
- `expiresAt` is the server time rounded up to a whole second, plus `HOLD_DURATION_SECONDS`.
- Source: `backend/src/SchoolAdmission.Api/Endpoints/ClassEndpoints.cs`, `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs`.

## Scenario 2: a student pays the fee in time

```mermaid
sequenceDiagram
    participant UI as Web App
    participant EP as Hold Endpoints
    participant SV as Admission Service
    participant DB as Database

    UI->>EP: POST /holds/ID/confirm with X-Student-Id header
    EP->>SV: ConfirmHoldAsync
    SV->>DB: BEGIN then SELECT hold row FOR UPDATE
    alt hold belongs to another student
        SV-->>UI: 403 NOT_HOLD_OWNER
    else already CONFIRMED
        SV-->>UI: 200 unchanged, idempotent
    else CANCELLED
        SV-->>UI: 409 HOLD_CANCELLED
    else time is up
        SV->>DB: mark EXPIRED then COMMIT
        SV-->>UI: 409 HOLD_EXPIRED
    else active HELD
        SV->>DB: set CONFIRMED and confirmedAt then COMMIT
        SV-->>UI: 200 with holdId and status CONFIRMED
    end
```

The browser sends the payment once, even on a double click (see the frontend test
`frontend/src/pages/ApplicationPage.test.tsx`). Because confirm is idempotent, a retry is safe.

## Scenario 3: a hold expires while the student watches

No request is needed for the seat to come back.

```mermaid
sequenceDiagram
    participant UI as Web App
    participant API as API Server
    participant SW as Hold Expiry Sweeper
    participant DB as Database

    loop every 3 seconds
        UI->>API: GET /holds/ID
        API->>DB: read hold
        API-->>UI: status HELD or EXPIRED (computed from server time)
    end
    loop every 1 second
        UI->>UI: countdown uses server clock offset from Date header
    end
    loop every 5 seconds
        SW->>DB: UPDATE HELD rows past expiresAt to EXPIRED
    end
```

When the countdown reaches zero, the page shows `EXPIRED` and disables the pay button before the
next poll. The sweeper only tidies stored rows.

## Scenario 4: the class list refreshes

```mermaid
sequenceDiagram
    participant UI as Web App
    participant API as API Server
    participant DB as Database

    loop every 3 seconds, skipped while a request is in flight
        UI->>API: GET classes
        API->>DB: select classes with held and confirmed counts
        API-->>UI: list with totalSeats, heldSeats, confirmedSeats, availableSeats
    end
```

Holds count as held only while `expiresAt` is later than the server time, so the numbers drop as
soon as a hold expires.

## Startup

On start, the API Server waits for the database (up to `DB_STARTUP_MAX_ATTEMPTS` tries, 2 seconds
apart by default). It then takes a PostgreSQL advisory lock and applies the EF Core migrations, so
several processes starting together do not migrate twice.

**Evidence:** `backend/src/SchoolAdmission.Api/Services/AdmissionService.cs`,
`backend/src/SchoolAdmission.Api/Endpoints/HoldEndpoints.cs`, `backend/src/SchoolAdmission.Api/Services/HoldExpirySweeper.cs`,
`backend/src/SchoolAdmission.Api/Infrastructure/DatabaseInitializer.cs`, `frontend/src/hooks/usePolledQuery.ts`,
`frontend/src/pages/ApplicationPage.test.tsx`
