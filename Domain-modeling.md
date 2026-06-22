# Domain Model

## Overview

The system manages school information, academic records, administrative operations, website content, and user access. The following entities represent the core business objects of the system.

---

# User

Represents a person who can access the system.

### Properties

* Id
* FullName
* Username
* Email
* Password
* PhoneNumber
* ProfilePhoto
* IsActive
* CreatedAt
* UpdatedAt

### Relationships

* Belongs to one Role
* May be linked to one Teacher
* May be linked to one Student

---

# Role

Represents a set of permissions assigned to users.

### Properties

* Id
* Name
* Description

### Relationships

* Has many Users

---

# Student

Represents a student enrolled in the school.

### Properties

* Id
* StudentCode
* FullName
* RollNumber
* class
* Section
* RegistrationNumber
* DateOfBirth
* Gender
* BloodGroup
* PhoneNumber
* Email
* Address
* GuardianName
* GuardianPhone
* AdmissionDate
* ProfilePhoto
* Status

### Relationships

* Has many Attendance Records
* Has many Results
* May have one User Account

---

# Teacher

Represents a teacher of the school.

### Properties

* Id
* FullName
* Designation
* Qualification
* DateOfBirth
* Gender
* PhoneNumber
* Email
* Address
* JoiningDate
* ProfilePhoto
* Status

### Relationships

* May have one User Account
* Records Attendance
* Publishes Notices

---

# Staff

Represents non-teaching employees.

### Properties

* Id
* FullName
* Designation
* Department
* PhoneNumber
* Email
* Address
* JoiningDate
* ProfilePhoto
* Status

### Relationships

* None

---

# GoverningBodyMember

Represents members of the governing committee.

### Properties

* Id
* FullName
* Designation
* Description
* Photo
* DisplayOrder
* Status

### Relationships

* None

---

# Notice

Represents announcements published by the school.

### Properties

* Id
* Title
* Description
* PublishDate
* Attachment
* IsPublished

### Relationships

* Created by one User

---

# Gallery

Represents a collection of images for an event or category.

### Properties

* Id
* Title
* Description
* Category
* EventDate
* CoverImage

### Relationships

* Has many Gallery Images

---

# GalleryImage

Represents an image belonging to a gallery.

### Properties

* Id
* ImageUrl
* Caption
* UploadedDate

### Relationships

* Belongs to one Gallery

---

# Achievement

Represents achievements of students, teachers, or the institution.

### Properties

* Id
* Title
* Description
* AchievementDate
* Category
* Image
* Status

### Relationships

* Optional Student
* Optional Teacher

---

# GloriousStudent

Represents students recognized for outstanding performance.

### Properties

* Id
* StudentName
* AchievementTitle
* AchievementDescription
* AchievementDate
* Photo

### Relationships

* May reference one Student

---

# AdmissionApplication

Represents a student's admission request.

### Properties

* Id
* ApplicantName
* DateOfBirth
* Gender
* GuardianName
* GuardianPhone
* Address
* AppliedClass
* PreviousSchool
* ApplicationDate
* Status

### Relationships

* None

---

# Attendance

Represents attendance records for students.

### Properties

* Id
* AttendanceDate
* Status
* Remarks

### Relationships

* Belongs to one Student
* Recorded by one Teacher

---

# Result

Represents academic examination results.

### Properties

* Id
* ExamName
* Subject
* Marks
* Grade
* GPA
* ExamDate
* Remarks

### Relationships

* Belongs to one Student

---

# ContactMessage

Represents messages submitted from the website.

### Properties

* Id
* Name
* Email
* Phone
* Subject
* Message
* SubmittedAt
* Status

### Relationships

* None

---

# SchoolInformation

Represents general information about the school.

### Properties

* Id
* SchoolName
* Motto
* History
* Mission
* Vision
* Address
* PhoneNumber
* Email
* Website
* PrincipalMessage
* Logo

### Relationships

* None

---

# Entity Relationship Summary

```text
Role
 └── Users

User
 ├── Teacher
 └── Student

Student
 ├── Attendances
 ├── Results
 └── GloriousStudent

Teacher
 ├── Attendances
 └── Notices

Gallery
 └── GalleryImages

Achievement
 ├── Student (Optional)
 └── Teacher (Optional)
 └── School
 

Notice
 └── User

Attendance
 ├── Student
 └── Teacher

Result
 └── Student
```
