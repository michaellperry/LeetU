# Database Model Documentation for LeetU

## Introduction

The LeetU application utilizes Entity Framework Core with a code-first approach to manage a SQLite database (Student.db). The database model consists of three primary entities: `Course`, `Student`, and `StudentCourse`. These entities support a simple educational system for managing student information, courses, and enrollments.

The `StudentContext` class serves as the DbContext, defining relationships, indexes, and constraints in the `OnModelCreating` method. The database structure supports many-to-many relationships between students and courses via the `StudentCourse` junction table, along with one-to-many relationships for addresses and student enrollments.

Key characteristics:
- **Database Type**: SQLite (file-based)
- **Approach**: Code-first with manual context configuration
- **Entities**: 3 core entities with basic relationships
- **Purpose**: Track student demographics, locations, and course registrations

## Entities

### Course Entity

**Properties**:
- `Id` (long): Primary key
- `Name` (string, not null): Required course name
- `Description` (string?, nullable): Optional course description
- `StartDate` (string?, nullable): Optional start date (stored as string)

**Relationships**:
- One-to-many with `StudentCourse` (navigation property: `ICollection<StudentCourse> StudentCourses`)

**Keys**:
- Primary: `Id`

**Constraints**:
- `Name` is not null

**Indexes**:
- Unique index on `Id` (IX_Course_Id)

**Notes**: Basic course information. `StartDate` as string may limit date operations; consider `DateTime` for better querying.

### Student Entity

**Properties**:
- `Id` (long): Primary key
- `Name` (string, not null): Required first name
- `Surname` (string, not null): Required last name
- `DateOfBirth` (string, not null): Required date of birth (stored as string, default: '01/01/1970')
- `Sex` (long): Gender identifier (likely an enum value)
- `AddressLine1` (string, not null): Required address line
- `AddressLine2` (string?, nullable): Optional additional address line
- `AddressLine3` (string?, nullable): Optional additional address line
- `Town` (string?, nullable): Optional town/city
- `County` (string?, nullable): Optional county/state
- `PostCode` (string?, nullable): Optional postal code

**Relationships**:
- One-to-many with `StudentCourse` (navigation property: `ICollection<StudentCourse> StudentCourses`)

**Keys**:
- Primary: `Id`

**Constraints**:
- `Name`, `Surname`, `DateOfBirth`, `AddressLine1` are not null
- Default value for `DateOfBirth`: '01/01/1970'

**Indexes**:
- Unique index on `Id` (IX_Student_Id)

**Notes**: `DateOfBirth` and `Sex` as strings/longs may require custom handling. `Sex` likely maps to an enum (e.g., from LeetU.Models.Sex).

### StudentCourse Entity

**Properties**:
- `Id` (long): Primary key (surrogate key for junction table)
- `StudentId` (long): Foreign key to `Student`
- `CourseId` (long): Foreign key to `Course`

**Relationships**:
- Many-to-one with `Course` (navigation property: `Course Course`)
- Many-to-one with `Student` (navigation property: `Student Student`)

**Keys**:
- Primary: `Id`
- Foreign: `StudentId`, `CourseId`

**Constraints**:
- All properties are not null
- Delete behavior: ClientSetNull for both foreign keys (sets FKs to null if referenced entities are deleted)

**Indexes**:
- Unique index on `Id` (IX_StudentCourse_Id)

**Notes**: Acts as a junction table for many-to-many between `Student` and `Course`. Uses a surrogate `Id` instead of composite key.

## Entity Relationship Diagram

```mermaid
erDiagram
    STUDENT ||--o{ STUDENTCOURSE : enrolls
    COURSE ||--o{ STUDENTCOURSE : has

    STUDENT {
        long Id PK
        string Name
        string Surname
        string DateOfBirth
        long Sex
        string AddressLine1
        string AddressLine2
        string AddressLine3
        string Town
        string County
        string PostCode
    }

    COURSE {
        long Id PK
        string Name
        string Description
        string StartDate
    }

    STUDENTCOURSE {
        long Id PK
        long StudentId FK
        long CourseId FK
    }
```

## Additional Notes

### Design Decisions
- Code-first approach with manual context configuration in `OnModelCreating`.
- Surrogate keys (`Id`) for all entities, including the junction table.
- String-based dates (`DateOfBirth`, `StartDate`) for simplicity, though this limits querying capabilities.
- `Sex` as `long` for enum-backed extensibility.
- ClientSetNull delete behavior to preserve data integrity by nullifying foreign keys instead of cascading deletes.

### Integration Points
- Connected to LeetU.Services and LeetU.Controllers for business logic and API endpoints.
- Models in LeetU.Models mirror entities (e.g., `Student` entity maps to `Student` model).
- Repositories (e.g., `StudentRepository`) provide data access layer.
- No external integrations visible (e.g., no third-party APIs or services).