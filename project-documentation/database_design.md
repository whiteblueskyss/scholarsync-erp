# School Management System — Database Design

Target: **SQL Server 2019+**, EF Core code-first compatible. Normalized to ~3NF. The companion file `school_management_schema.sql` is the runnable DDL.

This document explains *why* the schema looks the way it does, and where it deliberately departs from the original draft.

---

## What changed from your draft, and why

Your draft was a good foundation, but four things in it would have forced a painful rewrite within a year of going live. A senior engineer fixes these up front because they're cheap now and expensive later.

**1. No academic year / session.** You stored `AcademicYear` as a free-text string on `Examinations`. That string can't be joined, can't be validated, and means attendance, results, and enrollment have no shared notion of "which year". Introduced a first-class `AcademicYears` table that everything academic hangs off. There's a guarantee (filtered unique index) that exactly one year is marked current.

**2. Class/section stored directly on the student.** A student is in a different class every year. Storing `ClassId`/`SectionId` on `Students` means the moment you promote them, last year's class is gone — so historical attendance and results become unreadable ("which class was this mark for?"). Moved placement into `StudentEnrollments` (one row per student per year). `Students` now holds only stable identity. This is the single most important change.

**3. No way to assign teachers to subjects/classes.** The draft had Teachers and Subjects but nothing connecting them. There was literally no answer to "who teaches Math to Class 8B?". Added `TeacherAssignments` (teacher × subject × class × section × year) and `Sections.ClassTeacherId` for the homeroom teacher.

**4. Marks with no context.** `Results.Marks` was a bare number — out of what? pass mark? exam date? Added `ExamSubjects` (per exam, per class, per subject: full marks, pass marks, schedule). A `Result` points at an `ExamSubject`, so a mark is always interpretable. Grades aren't guessed either — `GradingScales` is a table, so `Grade`/`GradePoint` are derived from a single source of truth.

Smaller additions: `ClassSubjects` (curriculum — which subjects a class actually takes), RBAC permissions (`Permissions` + `RolePermissions`) instead of role-name string checks, `RefreshTokens` for JWT auth, and an `EnrolledStudentId` link so an approved admission can be traced to the real student record it became.

---

## Conventions applied to every table

| Concern | Decision |
|---|---|
| Primary key | `Id` — `INT IDENTITY`, or `BIGINT` for high-volume tables (`Attendances`, `Results`, `ContactMessages`, `RefreshTokens`) |
| Text | `NVARCHAR` everywhere, so non-Latin names are stored correctly |
| Timestamps | `DATETIME2(3)`, stored in **UTC** (`SYSUTCDATETIME()`) |
| Soft delete | `IsDeleted BIT DEFAULT 0`; rows are archived, never hard-deleted |
| Audit | `CreatedAt/CreatedBy`, `UpdatedAt/UpdatedBy` |
| Uniqueness | **Filtered** unique indexes `WHERE IsDeleted = 0`, so soft-deleting a record frees its email/code for reuse |
| Enums | `TINYINT` mapped to a C# enum (values documented in each table), instead of a lookup table per status |

**One deliberate trade-off to call out:** `CreatedBy`/`UpdatedBy` store a `Users.Id` but carry **no foreign key**. Audit trails should survive a user being removed, and FK-ing every audit column back to `Users` creates circular dependencies and cascade headaches. `Notices.CreatedBy` *is* a real FK because there it's a content-ownership relationship, not just an audit stamp. If your team wants strict integrity everywhere, add deferred FKs — but I'd advise against it.

---

## Entity catalog

**Identity & access:** `Roles`, `Permissions`, `RolePermissions`, `Users`, `RefreshTokens`
**Academic structure:** `AcademicYears`, `Classes`, `Sections`, `Subjects`, `ClassSubjects`
**People:** `Students`, `Teachers`, `StaffMembers`
**Enrollment & teaching:** `StudentEnrollments`, `TeacherAssignments`
**Attendance:** `Attendances`
**Exams & results:** `Examinations`, `ExamSubjects`, `GradingScales`, `Results`
**Admissions:** `AdmissionApplications`
**Public site / CMS:** `Notices`, `Galleries`, `GalleryImages`, `Achievements`, `GoverningBodyMembers`, `ContactMessages`, `SchoolInformation`

---

## Core relationships (ERD)

```mermaid
erDiagram
    Roles ||--o{ Users : has
    Roles ||--o{ RolePermissions : grants
    Permissions ||--o{ RolePermissions : in
    Users ||--o| Students : "login"
    Users ||--o| Teachers : "login"
    Users ||--o{ RefreshTokens : issues

    AcademicYears ||--o{ StudentEnrollments : scopes
    AcademicYears ||--o{ TeacherAssignments : scopes
    AcademicYears ||--o{ Examinations : scopes

    Classes ||--o{ Sections : "divided into"
    Classes ||--o{ ClassSubjects : teaches
    Subjects ||--o{ ClassSubjects : in
    Teachers ||--o| Sections : "class teacher"

    Students ||--o{ StudentEnrollments : "placed by"
    Classes  ||--o{ StudentEnrollments : in
    Sections ||--o{ StudentEnrollments : in

    Teachers ||--o{ TeacherAssignments : teaches
    Subjects ||--o{ TeacherAssignments : of
    Sections ||--o{ TeacherAssignments : in

    StudentEnrollments ||--o{ Attendances : records
    Teachers ||--o{ Attendances : "recorded by"

    Examinations ||--o{ ExamSubjects : "has papers"
    Classes ||--o{ ExamSubjects : for
    Subjects ||--o{ ExamSubjects : of
    ExamSubjects ||--o{ Results : "marked in"
    StudentEnrollments ||--o{ Results : earns
    GradingScales ||..o{ Results : "grades (lookup)"

    Classes ||--o{ AdmissionApplications : "applied to"
    Students ||--o| AdmissionApplications : "becomes"

    Galleries ||--o{ GalleryImages : contains
    Students ||--o{ Achievements : earns
    Teachers ||--o{ Achievements : earns
    Users ||--o{ Notices : authors
```

---

## How common questions are answered

- **Current roster of Class 8B** → `StudentEnrollments` joined to the current `AcademicYears` row, filtered by class + section.
- **A student's full history** → all `StudentEnrollments` for that `StudentId`, ordered by year. Each carries its own attendance and results.
- **Who teaches what** → `TeacherAssignments` for the current year.
- **A report card** → `Results` → `ExamSubjects` (gives full/pass marks and subject) for one `StudentEnrollment` and `Examination`; percentage drives `GradingScales`.
- **Promotion at year end** → create new `StudentEnrollments` rows for the next year; last year's rows (and all their attendance/results) stay perfectly intact.

---

## Built to grow into an ERP

The schema is shaped so the next modules bolt on without touching what exists:

- **Fees / Finance** → `FeeStructures`, `Invoices`, `Payments` referencing `StudentEnrollments` + `AcademicYears`.
- **Timetable / Routine** → `Periods`, `TimetableSlots` referencing `TeacherAssignments`.
- **Parent portal** → a `Parents`/`Guardians` table + `StudentGuardians` junction (the `Guardian*` columns on `Students` are a deliberately simple placeholder you can normalize later).
- **Library, Transport, Hostel, Notifications (SMS/email)** → all attach to `Students`/`StudentEnrollments` cleanly.

Because soft delete, audit columns, and academic-year scoping are already universal, those modules inherit the same patterns instead of inventing new ones.

---

## Two things to decide for your context

1. **Hard vs soft "current class".** Source of truth is `StudentEnrollments`. If you find yourself joining to it on every screen, a denormalized `CurrentEnrollmentId` pointer on `Students` is a fair performance shortcut — just keep it updated in the promotion transaction.
2. **PK width.** I used `BIGINT` only where rows accumulate fastest (attendance, results). If you expect very large scale, standardize on `BIGINT` everywhere from day one; migrating int→bigint later is disruptive.
