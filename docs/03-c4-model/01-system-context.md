# C4 Level 1: System Context, School Admission System

This diagram shows the School Admission System as one box, with the two kinds of people who use it.
It is for everyone, including people who have never seen the code. No external system is called at
run time, so none is drawn.

```mermaid
flowchart TB
    admin(["<b>School admin</b><br/>[Person]<br/>Creates classes and sees seat counts"])
    guardian(["<b>Guardian or student</b><br/>[Person]<br/>Applies for a seat, pays the fee or cancels"])
    system["<b>School Admission System</b><br/>[Software System]<br/>Holds seats in school classes, first come, first served"]

    admin -->|"Creates classes and views seat counts using<br/>[HTTPS in a web browser]"| system
    guardian -->|"Applies for a seat, pays and cancels using<br/>[HTTPS in a web browser]"| system

    classDef c4person fill:#08427b,stroke:#052e56,color:#ffffff
    classDef c4system fill:#1168bd,stroke:#0b4884,color:#ffffff
    class admin,guardian c4person
    class system c4system
```

## Elements

| Element | Type | Technology | Responsibility |
|---------|------|------------|----------------|
| School admin | Person | Web browser | Creates classes (name and number of seats) and reads seat counts. There is no admin login. |
| Guardian or student | Person | Web browser | Enters the 17-digit birth registration number, applies for a seat, pays the simulated fee, cancels, and lists their applications. |
| School Admission System | Software system | See [Level 2](02-container.md) | Holds a seat for a limited time and confirms or releases it. |

## Relationships

| From | To | Description | Protocol / technology |
|------|----|-------------|-----------------------|
| School admin | School Admission System | Creates classes and views seat counts | HTTPS in a web browser |
| Guardian or student | School Admission System | Applies, pays and cancels; lists own applications | HTTPS in a web browser |

Scope: the system is the code in this repository. Hosting (see [Level 5](05-deployment.md)) and the
browser are not part of the box.

**Evidence:** `README.md` (Using the app), `ASSUMPTIONS.md` (No admin login, Payment is simulated),
`frontend/src/App.tsx`
