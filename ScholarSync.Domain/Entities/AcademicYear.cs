namespace ScholarSync.Domain.Entities;

public class AcademicYear : BaseEntity
{
    public string Name { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsActive { get; set; }

    public ICollection<StudentEnrollment> StudentEnrollments { get; set; } = new List<StudentEnrollment>();
    public ICollection<TeacherClassSubject> TeacherClassSubjects { get; set; } = new List<TeacherClassSubject>();
    public ICollection<ClassTeacherAssignment> ClassTeacherAssignments { get; set; } = new List<ClassTeacherAssignment>();
    public ICollection<Exam> Exams { get; set; } = new List<Exam>();
    public ICollection<GradeScale> GradeScales { get; set; } = new List<GradeScale>();
}
