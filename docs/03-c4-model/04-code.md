# C4 Level 4: Code, the core domain model

This diagram shows the core domain model: a class (one admission group with a fixed number of seats)
and the holds that occupy its seats. It is drawn only for the domain, because the code has two clear
entities and one status enumeration. Other classes (endpoints, services, DTOs) are not drawn here.

```mermaid
classDiagram
    class SchoolClass {
        +string id
        +string name
        +int totalSeats
        +DateTimeOffset createdAt
    }
    class AdmissionHold {
        +string id
        +string classId
        +string studentId
        +HoldStatus status
        +DateTimeOffset createdAt
        +DateTimeOffset expiresAt
        +DateTimeOffset confirmedAt
        +DateTimeOffset cancelledAt
    }
    class HoldStatus {
        <<enumeration>>
        HELD
        CONFIRMED
        EXPIRED
        CANCELLED
    }
    SchoolClass "1" --> "*" AdmissionHold : has holds
    AdmissionHold --> HoldStatus : has status
```

## Elements

| Element | Type | Source path | Meaning |
|---------|------|-------------|---------|
| SchoolClass | Entity (table `classes`) | `backend/src/SchoolAdmission.Api/Domain/SchoolClass.cs` | One admission group, for example "Class 6 - Morning Shift". Every shift is its own class with its own seats. |
| AdmissionHold | Entity (table `holds`) | `backend/src/SchoolAdmission.Api/Domain/AdmissionHold.cs` | A seat held for one student in one class. Becomes an admission when confirmed in time. `confirmedAt` and `cancelledAt` are set only once the hold reaches that state. |
| HoldStatus | Enumeration | `backend/src/SchoolAdmission.Api/Domain/HoldStatus.cs` | `HELD`, `CONFIRMED`, `EXPIRED` or `CANCELLED`. Stored in `holds.status`, checked by a check constraint. |

The `studentId` field is the student's 17-digit birth registration number, which is personal data
(see [ADR-0004](../04-adr/0004-identify-students-by-birth-registration-number.md)). No values are shown here.

## Relationships

| From | To | Cardinality | Description |
|------|----|-------------|-------------|
| SchoolClass | AdmissionHold | 1 to many | A class has many holds. A foreign key `fk_holds_classes_class_id` restricts deletion of a class that has holds. |
| AdmissionHold | HoldStatus | many to 1 | Each hold has one status. The hold's effective status at a given time is `EXPIRED` when it is still `HELD` but its time is up. |

Rules that the model enforces (see [arc42 section 8](../02-arc42/08-crosscutting-concepts.md#persistence)):

- `total_seats > 0`, and the class name is 1 to 100 characters.
- `status` is one of the four values, and `student_id` is exactly 17 ASCII digits.
- At most one `HELD` or `CONFIRMED` hold per student per class (partial unique index).

**Evidence:** `backend/src/SchoolAdmission.Api/Domain/SchoolClass.cs`,
`backend/src/SchoolAdmission.Api/Domain/AdmissionHold.cs`, `backend/src/SchoolAdmission.Api/Domain/HoldStatus.cs`,
`backend/src/SchoolAdmission.Api/Data/AdmissionDbContext.cs`
