# 1. Introduction and goals

The School Admission System is an online admission service for a school, where a student applies
for a seat in a class and paying the fee in time confirms it. This section says what the system does,
the quality goals that matter most, and who it is for.

**Last updated**: 2026-12-06

## Purpose

The School Admission System is an online admission service for a school. Seats are first come,
first served. Each class and shift (for example "Class 6 - Morning Shift") has a fixed number of
seats. A student applies for a class and the application holds a seat for a limited time. Paying the
admission fee in time confirms the admission. If the fee is not paid in time, the seat is released
automatically. Payment is simulated in this version.

Source: `README.md` and `ASSUMPTIONS.md`.

## Requirements overview

The full list of requirements, with design links, code paths, tests and status, is in the
[RTM](../05-rtm/README.md). The key features are:

- Create a class with a name and a number of seats (FR-01, [RTM](../05-rtm/README.md#functional-requirements)).
- Show, for each class, the total, held, confirmed and free seats. The list refreshes every 3 seconds (FR-02).
- Apply for a seat. One active application per student per class (FR-04, FR-05).
- Show an application with a live countdown. The status changes to `EXPIRED` when the time is up (FR-15).
- Pay the fee (simulated) or cancel an application (FR-08, FR-09).
- Show every application of one student, using the student's 17-digit birth registration number (FR-10, FR-11).
- Run locally with Docker Compose, or on Vercel (NFR-07, FR-18).

## Quality goals

| Priority | Quality goal (ISO 25010) | Motivation | Requirement |
|----------|--------------------------|------------|-------------|
| 1 | Functional suitability (correctness): a class never holds more applications than it has seats | Overbooking breaks the core promise of first come, first served. See [ADR-0002](../04-adr/0002-serialise-seat-booking-with-postgres-row-lock.md). | NFR-01, NFR-02 ([RTM](../05-rtm/README.md#non-functional-requirements)) |
| 2 | Reliability (automatic release): an unpaid seat comes back on time | Seats must not stay blocked. See [ADR-0003](../04-adr/0003-compute-hold-expiry-on-read.md). | FR-06 ([RTM](../05-rtm/README.md#functional-requirements)) |
| 3 | Usability (clear and predictable errors): bad input is a 4xx with a stable `code`, never a 500 | The UI maps each code to a plain message. | NFR-03, NFR-04 ([RTM](../05-rtm/README.md#non-functional-requirements)) |
| 4 | Portability (easy to run): one command starts the whole stack | `docker compose up --build` needs nothing else installed. | NFR-07 ([RTM](../05-rtm/README.md#non-functional-requirements)) |

## Stakeholders

| Role | Interest |
|------|----------|
| School admin | Create classes and see seat counts. The README describes the UI as the one for "the school admin and guardians". |
| Guardian or student | Apply, pay or cancel, and see the status of applications. |
| Maintainer or developer | Keep the rules correct, change the code safely and run the tests. |

**Evidence:** `README.md`, `ASSUMPTIONS.md`, `docker-compose.yml`, `frontend/src/pages/ClassListPage.tsx`,
`frontend/src/pages/ApplicationPage.tsx`
