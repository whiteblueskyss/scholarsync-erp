using ScholarSync.Domain.Enums;

namespace ScholarSync.Domain.Entities;

public class ClassSection : BaseEntity
{
    public long ClassId { get; set; }

    public Section SectionName { get; set; }
    public string? RoomNumber { get; set; }
    public int Capacity { get; set; }

    public SchoolClass SchoolClass { get; set; } = null!;
    public ICollection<ClassTeacherAssignment> ClassTeacherAssignments { get; set; } = new List<ClassTeacherAssignment>();
    public ICollection<StudentEnrollment> StudentEnrollments { get; set; } = new List<StudentEnrollment>();
    public ICollection<TeacherClassSubject> TeacherClassSubjects { get; set; } = new List<TeacherClassSubject>();
    public ICollection<ExamSchedule> ExamSchedules { get; set; } = new List<ExamSchedule>();
    public ICollection<StudentAttendance> StudentAttendances { get; set; } = new List<StudentAttendance>();
}
