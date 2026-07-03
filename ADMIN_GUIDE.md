# ScholarSync — Admin Operations Guide

This guide explains how the system works end-to-end and what an admin needs to do, in what order, to keep the school running. Each section explains **what it is**, **when to do it**, and **what depends on it**.

---

## Table of Contents

1. [System Overview](#1-system-overview)
2. [One-Time Initial Setup](#2-one-time-initial-setup)
3. [Declaring a New Academic Year](#3-declaring-a-new-academic-year)
4. [Setting Up Classes, Sections & Subjects](#4-setting-up-classes-sections--subjects)
5. [Managing Teachers](#5-managing-teachers)
6. [Managing Staff](#6-managing-staff)
7. [Admission Process](#7-admission-process)
8. [Adding Students Directly](#8-adding-students-directly)
9. [Student Enrollment](#9-student-enrollment)
10. [Assigning Class Teachers](#10-assigning-class-teachers)
11. [Assigning Subject Teachers](#11-assigning-subject-teachers)
12. [Exam Management](#12-exam-management)
13. [Attendance Management](#13-attendance-management)
14. [Grade Scale Configuration](#14-grade-scale-configuration)
15. [Notices](#15-notices)
16. [Gallery Management](#16-gallery-management)
17. [User Accounts & Roles](#17-user-accounts--roles)
18. [Full Year Workflow at a Glance](#18-full-year-workflow-at-a-glance)

---

## 1. System Overview

ScholarSync manages the academic operations of a school for **Classes 6 through 10**, with sections A–E per class. The core data model revolves around an **Academic Year** — almost everything (enrollments, exams, teacher assignments, attendance) is scoped to a specific year.

**Key entities and their relationships:**

```
AcademicYear
  └── ClassTeacherAssignment  (which teacher is the class teacher of a section this year)
  └── TeacherClassSubject     (which teacher teaches which subject to which section this year)
  └── StudentEnrollment       (which students are enrolled in which section this year)
  └── Exam
        └── ExamSchedule      (per section, per subject)
              └── StudentResult

SchoolClass (e.g. Class 6)
  └── ClassSection (e.g. Class 6-A)
        └── ClassSubject (which subjects are offered in this class)

Student
  └── Guardian (one or more, one marked as primary)
  └── StudentEnrollment (per academic year)

Teacher
  └── ClassTeacherAssignment (class teacher role)
  └── ClassSubjectAssignments (subject teaching assignments)
  └── TeacherAttendance

Staff
  └── StaffAttendance
```

---

## 2. One-Time Initial Setup

Do this **once** before the system is used for the first time.

### 2.1 Create Roles

Define the access roles for system users. Examples:
- `Admin`
- `Teacher`
- `Staff`
- `Student`
- `Guardian`

Each `User` account is linked to exactly one `Role`.

### 2.2 Create the Admin User

Create a `User` record with the Admin role. This user will perform all initial configuration.

### 2.3 Define Exam Types

Exam types are templates that describe the category of an exam. Create these once and reuse them every year.

**Examples:**

| Name | Description | Total Marks Weightage |
|---|---|---|
| First Term Exam | Mid-year assessment | 100 |
| Annual Exam | End-of-year final | 100 |
| Class Test | Weekly/monthly test | 20 |
| Assignment | Coursework marks | 30 |

These are referenced when you create an `Exam` for any academic year.

---

## 3. Declaring a New Academic Year

**When:** At the start of each school year (or a few weeks before it begins).

**What it does:** Creates the container that all enrollments, exams, teacher assignments, and attendance records for that year will belong to.

**Fields:**

| Field | Description |
|---|---|
| Name | e.g. `2025-2026` |
| StartDate | First day of the academic year |
| EndDate | Last day of the academic year |
| IsActive | Mark `true` for the currently running year |

> Only one Academic Year should have `IsActive = true` at a time. Deactivate the previous year when you activate the new one.

**What depends on this:** Everything else in steps 4–12 requires an active academic year.

---

## 4. Setting Up Classes, Sections & Subjects

### 4.1 Create School Classes

School classes represent grade levels. These are created **once** and reused across years.

**Supported classes:** 6, 7, 8, 9, 10

Each `SchoolClass` has a name (e.g. "Class Six") and is tied to a `StudentClass` enum value.

### 4.2 Create Class Sections

A section is a division within a class (e.g. Class 6-A, Class 6-B).

**Fields:**

| Field | Description |
|---|---|
| ClassId | Which SchoolClass this section belongs to |
| SectionName | A, B, C, D, or E |
| RoomNumber | Optional room identifier |
| Capacity | Maximum number of students |

> Create sections once. They persist across academic years.

### 4.3 Assign Subjects to Classes (ClassSubject)

This defines which subjects are taught in each class. For example, Class 6 may have Mathematics, English, Science, Bengali, Social Studies, Religion.

**Fields:**

| Field | Description |
|---|---|
| ClassId | Which SchoolClass |
| SubjectId | Which Subject |
| WeeklyPeriods | How many periods per week |

> **Prerequisite:** Subjects must be created first (add a Subject record with a name and optional code), then linked to a class.

---

## 5. Managing Teachers

### 5.1 Add a Teacher

**When:** When a new teacher joins the school.

**Key fields:**

| Field | Description |
|---|---|
| EmployeeId | Unique ID (e.g. `TCH-001`) |
| FullName | Full legal name |
| Designation | e.g. `Assistant Teacher`, `Senior Teacher`, `Head of Department` |
| Email / PhoneNumber | Contact details |
| DateOfBirth | For records |
| Gender | Male / Female / Other |
| BloodGroup | Optional |
| NationalId | National identity number |
| PresentAddress / PermanentAddress | Addresses |
| EducationalQualification | Highest qualification |
| JoiningDate | Date the teacher joined |
| EmploymentType | Permanent / Contractual / PartTime / Visiting |
| PhotoUrl | Profile photo (upload URL) |
| IsActive | `true` by default |

### 5.2 Create a User Account for the Teacher (Optional)

If the teacher needs to log in to the system (e.g. to mark attendance or enter results), create a `User` record linked to their `Teacher` record via `UserId`.

---

## 6. Managing Staff

### 6.1 Add a Staff Member

Staff are non-teaching employees (e.g. librarian, accountant, peon).

**Key fields:** EmployeeId, FullName, Designation, Department, PhoneNumber, Email, JoiningDate, EmploymentType, IsActive.

Like teachers, a `User` account can optionally be linked to a staff member.

---

## 7. Admission Process

This is the end-to-end flow for a new student applying to join the school.

### Step 1 — Application Submission

A new `AdmissionApplication` is created with:

| Field | Description |
|---|---|
| ApplicationNumber | Auto-generated unique number |
| ApplicantName | Name of the student applying |
| DateOfBirth | Applicant's DOB |
| FatherName / MotherName | Parent names |
| GuardianPhone / Email | Contact |
| PresentAddress / PermanentAddress | Addresses |
| AppliedClass | Which class (6–10) they are applying for |
| PreviousSchool | Last school attended (optional) |
| PreviousGPA | Previous result (optional) |
| ApplicationDate | Date of application |
| Status | Starts as `Pending` |

### Step 2 — Upload Documents

Attach supporting documents to the application:
- Birth certificate
- Previous school certificate
- Transfer certificate
- Passport photo
- Any other required documents

Each document is a `AdmissionDocument` record with a `DocumentUrl` and `DocumentName`.

### Step 3 — Review the Application

An admin user reviews the application and updates the status:

| Status | Meaning |
|---|---|
| `Pending` | Just submitted, not reviewed yet |
| `UnderReview` | Admin is currently evaluating |
| `Approved` | Application accepted |
| `Rejected` | Application declined |
| `Waitlisted` | On hold, may be accepted later |

Set `ReviewedByUserId`, `ReviewDate`, and optionally `ReviewRemarks` when updating the status.

### Step 4 — Create the Student Record (on Approval)

Once the application status is `Approved`, create a `Student` record and link it to the application via `AdmissionApplicationId`. See [Section 8](#8-adding-students-directly) for the student fields.

---

## 8. Adding Students Directly

Students can also be added without going through the admission application flow (e.g. for existing students being migrated into the system).

**Key fields:**

| Field | Description |
|---|---|
| StudentId | Unique student ID (e.g. `STU-2025-001`) |
| FullName | Full name |
| DateOfBirth | Date of birth |
| Gender | Male / Female / Other |
| BloodGroup | Optional |
| Email / PhoneNumber | Optional contact |
| BirthCertificateId | Optional |
| PermanentAddress / CurrentAddress | Addresses |
| PhotoUrl | Profile photo |
| AdmissionDate | Date admitted to school |
| IsActive | `true` for active students |

### 8.1 Add Guardians

Every student should have at least one guardian. One guardian must be marked as `IsPrimary = true`.

**Guardian fields:**

| Field | Description |
|---|---|
| StudentId | Which student this guardian belongs to |
| FullName | Guardian's full name |
| Relationship | Father / Mother / Uncle / Aunt / Sibling / Other |
| PhoneNumber / Email | Contact |
| Occupation | Optional |
| NationalId | Optional |
| Address | Optional |
| IsPrimary | `true` for the main contact guardian |

---

## 9. Student Enrollment

**When:** At the start of each academic year, after the year has been declared.

Enrollment links a student to a specific class section for a specific academic year.

**Fields:**

| Field | Description |
|---|---|
| StudentId | The student being enrolled |
| ClassSectionId | Which class section (e.g. Class 7-B) |
| AcademicYearId | The current academic year |
| RollNumber | Unique roll number within the section |
| EnrollmentDate | Date of enrollment |
| IsActive | `true` for current enrollment |

> **Important:** A student can only be enrolled once per academic year. When a student is promoted to the next class next year, create a new enrollment record for the new academic year and new section.

**Prerequisites before enrolling:**
- Academic Year must exist and be active
- Student record must exist
- Class Section must exist

---

## 10. Assigning Class Teachers

**When:** At the start of each academic year, after sections are set up.

A **Class Teacher** is the primary responsible teacher for a class section. Each section gets one class teacher per academic year.

**Fields:**

| Field | Description |
|---|---|
| TeacherId | The teacher being assigned |
| ClassSectionId | Which section (e.g. Class 8-A) |
| AcademicYearId | The academic year |
| AssignedDate | Date of assignment |

> Each class section can have only **one** class teacher per academic year (enforced by a unique index on `ClassSectionId + AcademicYearId`).

**Prerequisites:**
- Teacher must exist
- Class Section must exist
- Academic Year must exist

---

## 11. Assigning Subject Teachers

**When:** At the start of each academic year.

A subject teacher assignment (`TeacherClassSubject`) defines who teaches which subject to which class section in which academic year.

**Fields:**

| Field | Description |
|---|---|
| TeacherId | The teacher |
| ClassSectionId | Which section |
| SubjectId | Which subject |
| AcademicYearId | The academic year |
| IsActive | `true` for active assignments |

> One teacher can teach multiple subjects across multiple sections. Multiple teachers should not be assigned the same subject to the same section in the same year.

---

## 12. Exam Management

### 12.1 Create an Exam

An `Exam` is a single examination event (e.g. "First Term Examination 2025").

**Fields:**

| Field | Description |
|---|---|
| ExamTypeId | The type (e.g. First Term, Annual) |
| AcademicYearId | Current academic year |
| Name | Full name of the exam |
| StartDate / EndDate | Overall exam period |
| Status | `Scheduled` → `Ongoing` → `Completed` / `Cancelled` |
| IsResultPublished | Set `true` when results are released |

### 12.2 Create Exam Schedules

For each exam, create an `ExamSchedule` per class section per subject. This defines when and where each paper will be held.

**Fields:**

| Field | Description |
|---|---|
| ExamId | Which exam |
| ClassSectionId | Which class section is sitting this paper |
| SubjectId | Which subject paper |
| ExamDate | Date of this paper |
| StartTime / EndTime | Paper timing |
| TotalMarks | Full marks for this paper |
| PassMarks | Minimum passing marks |
| Venue | Optional room/hall name |

### 12.3 Update Exam Status

Change the exam status as the exam progresses:

```
Scheduled → Ongoing → Completed
                    → Cancelled
```

### 12.4 Enter Student Results

After each exam schedule is completed, enter a `StudentResult` for each student:

| Field | Description |
|---|---|
| StudentEnrollmentId | Which enrolled student |
| ExamScheduleId | Which exam paper |
| MarksObtained | Marks scored (null if absent) |
| Grade | Letter grade (e.g. A+, A, B) |
| GradePoint | Numeric grade point |
| Remarks | Optional notes |
| IsAbsent | `true` if student did not appear |
| IsPublished | `false` until officially published |

### 12.5 Publish Results

Set `IsResultPublished = true` on the `Exam` and `IsPublished = true` on individual `StudentResult` records when results are ready to be shared.

---

## 13. Attendance Management

Attendance is tracked separately for students, teachers, and staff.

### 13.1 Student Attendance

Recorded per enrollment per day per class section.

| Field | Description |
|---|---|
| StudentEnrollmentId | Which enrolled student |
| ClassSectionId | Their class section |
| RecordedByTeacherId | Teacher who marked it (optional) |
| Date | Attendance date |
| Status | Present / Absent / Late / HalfDay / Excused |
| Remarks | Optional note |

### 13.2 Teacher Attendance

| Field | Description |
|---|---|
| TeacherId | The teacher |
| Date | Attendance date |
| Status | Present / Absent / Late / HalfDay / Excused |
| Remarks | Optional note |

### 13.3 Staff Attendance

| Field | Description |
|---|---|
| StaffId | The staff member |
| Date | Attendance date |
| Status | Present / Absent / Late / HalfDay / Excused |
| Remarks | Optional note |

> Attendance should be marked daily. One record per person per date.

---

## 14. Grade Scale Configuration

Grade scales define how marks translate to letter grades and grade points.

**Fields:**

| Field | Description |
|---|---|
| AcademicYearId | Optional — if null, applies as a global default |
| GradeLetter | e.g. `A+`, `A`, `B`, `C`, `F` |
| MinPercentage | Lower bound of this grade band |
| MaxPercentage | Upper bound |
| GradePoint | Numeric value (e.g. 5.00, 4.00) |
| Description | Optional label |

**Example scale:**

| Grade | Min % | Max % | GPA |
|---|---|---|---|
| A+ | 80 | 100 | 5.00 |
| A | 70 | 79 | 4.00 |
| A- | 60 | 69 | 3.50 |
| B | 50 | 59 | 3.00 |
| C | 40 | 49 | 2.00 |
| D | 33 | 39 | 1.00 |
| F | 0 | 32 | 0.00 |

> If you want a different scale for a specific year, set `AcademicYearId`. Otherwise leave it null for the global default.

---

## 15. Notices

Notices are announcements published to specific audiences.

**Fields:**

| Field | Description |
|---|---|
| Title | Short notice title |
| Content | Full notice body |
| PublishedDate | When to show it |
| ExpiryDate | When to stop showing it (optional) |
| Target | All / Students / Teachers / Staff / Guardians |
| AttachmentUrl | Optional file attachment |
| CreatedByUserId | Admin user who created it |

**Targets:**

| Target | Audience |
|---|---|
| `All` | Everyone |
| `Students` | Students only |
| `Teachers` | Teachers only |
| `Staff` | Non-teaching staff only |
| `Guardians` | Parents and guardians only |

---

## 16. Gallery Management

The gallery stores school photos organized by category.

### 16.1 Create a Category

A `GalleryCategory` groups related images (e.g. "Annual Sports Day 2025", "Prize Giving Ceremony").

**Fields:** Name, Description, CoverImageUrl, IsPublished, DisplayOrder.

### 16.2 Add Images

A `GalleryImage` belongs to a category.

**Fields:**

| Field | Description |
|---|---|
| CategoryId | Which category |
| Title | Image title |
| Description | Optional caption |
| ImageUrl | URL of the uploaded image |
| TakenDate | Optional date photo was taken |
| IsPublished | Show or hide the image |
| DisplayOrder | Sort order within category |

---

## 17. User Accounts & Roles

### 17.1 Roles

A `Role` simply has a name (e.g. Admin, Teacher, Student). Every user must have a role.

### 17.2 Users

A `User` represents a login account. It can be linked to a Teacher, Staff member, or Student via their respective `UserId` foreign keys.

**Fields:** Username, Email, PasswordHash, RoleId, IsActive, and optionally profile fields.

> Do not create user accounts for everyone by default. Create them only for people who need to log in to the system.

---

## 18. Full Year Workflow at a Glance

Below is the recommended order of operations at the start of each new school year:

```
1.  Declare a new Academic Year
       └─ Set IsActive = true, deactivate the previous year

2.  Verify School Classes exist (Class 6–10)
       └─ Create if missing

3.  Verify Class Sections exist for all classes
       └─ Create new sections if class size has changed

4.  Verify Subjects exist and are linked to classes (ClassSubject)
       └─ Add new subjects or adjust WeeklyPeriods if curriculum changed

5.  Add new Teachers (if any joined)
       └─ Create User accounts for those who need system access

6.  Add new Staff (if any joined)

7.  Process Admission Applications (for new students)
       └─ Review → Approve/Reject
       └─ Create Student records for approved applications
       └─ Add Guardians for each new student

8.  Enroll all students
       └─ Returning students: new enrollment in their new class section
       └─ New students: enrollment in their assigned section
       └─ Assign Roll Numbers

9.  Assign Class Teachers to every section

10. Assign Subject Teachers to every section for every subject

11. Configure Grade Scale (if different from last year)

12. Create Exam Types (if new types needed)

--- During the year ---

13. Mark daily attendance (Student, Teacher, Staff)

14. Create Exams as they approach
       └─ Add Exam Schedules (per section, per subject)
       └─ Update Status: Scheduled → Ongoing → Completed

15. Enter Student Results after each exam

16. Publish Results when approved

17. Post Notices as needed

18. Add Gallery images for events
```

---

> **Soft Delete:** All entities have an `IsDeleted` flag. Deleting a record marks it as deleted rather than removing it from the database. Always use the provided delete endpoints — do not manually set this flag in the database.

> **Audit Trail:** Every record tracks `CreatedBy`, `UpdatedBy`, `CreatedAt`, and `UpdatedAt` automatically. These reference User IDs and are set by the system.
