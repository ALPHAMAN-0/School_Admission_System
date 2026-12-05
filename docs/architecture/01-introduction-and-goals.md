# 1. Introduction and goals

**Last updated**: 2026-12-05

## Purpose

The School Admission System is an online admission service for a school. Seats are first come,
first served. Each class and shift (for example "Class 6 - Morning Shift") has a fixed number of
seats. A student applies for a class and the application holds a seat for a limited time. Paying the
admission fee in time confirms the admission. If the fee is not paid in time, the seat is released
automatically. Payment is simulated in this version.

Source: `README.md` and `ASSUMPTIONS.md`.

## Key features

- Create a class with a name and a number of seats.
- Show, for each class, the total, held, confirmed and free seats. The list refreshes every 3 seconds.
- Apply for a seat. One active application per student per class.
- Show an application with a live countdown. The status changes to `EXPIRED` when the time is up.
- Pay the fee (simulated) or cancel an application.
- Show every application of one student, using the student's 17-digit birth registration number.
- Run locally with Docker Compose, or on Vercel.

## Top quality goals

| Priority | Goal | Why it matters |
|----------|------|----------------|
| 1 | Seat correctness: a class never holds more applications than it has seats | Overbooking breaks the core promise of first come, first served. See [ADR-0002](../adr/0002-serialise-seat-booking-with-postgres-row-lock.md). |
| 2 | Automatic release: an unpaid seat comes back on time | Seats must not stay blocked. See [ADR-0003](../adr/0003-compute-hold-expiry-on-read.md). |
| 3 | Clear and predictable errors: bad input is a 4xx with a stable `code`, never a 500 | The UI maps each code to a plain message. |
| 4 | Easy to run: one command starts the whole stack | `docker compose up --build` needs nothing else installed. |

## Stakeholders

| Role | Interest |
|------|----------|
| School admin staff | Create classes and see seat counts. The README describes the UI as the one for "the school admin and guardians". |
| Guardians and students | Apply, pay or cancel, and see the status of applications. |
| Maintainers and developers | Keep the rules correct, change the code safely and run the tests. |
