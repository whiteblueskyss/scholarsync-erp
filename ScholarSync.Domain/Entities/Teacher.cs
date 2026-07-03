using ScholarSync.Domain.Enums;

namespace ScholarSync.Domain.Entities;

public class Teacher : BaseEntity
{
    public string EmployeeId { get; set; } = null!;
    public long? UserId { get; set; }
    public string Designation { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public BloodGroup BloodGroup { get; set; }
    public string NationalId { get; set; } = null!;
    public string PresentAddress { get; set; } = null!;
    public string PermanentAddress { get; set; } = null!;
    public string EducationalQualification { get; set; } = null!;
    public DateOnly JoiningDate { get; set; }
    public EmploymentType EmploymentType { get; set; }
    public string? PhotoUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public User? User { get; set; }
    public ICollection<ClassTeacherAssignment> ClassTeacherAssignments { get; set; } = new List<ClassTeacherAssignment>();
    public ICollection<TeacherClassSubject> ClassSubjectAssignments { get; set; } = new List<TeacherClassSubject>();
    public ICollection<TeacherAttendance> Attendances { get; set; } = new List<TeacherAttendance>();
    public ICollection<StudentAttendance> RecordedAttendances { get; set; } = new List<StudentAttendance>();
}
