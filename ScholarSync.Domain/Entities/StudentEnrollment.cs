namespace ScholarSync.Domain.Entities;

public class StudentEnrollment : BaseEntity
{
    public long StudentId { get; set; }
    public long ClassSectionId { get; set; }
    public long AcademicYearId { get; set; }

    public string RollNumber { get; set; } = null!;
    public DateOnly EnrollmentDate { get; set; }
    public bool IsActive { get; set; } = true;

    public Student Student { get; set; } = null!;
    public ClassSection ClassSection { get; set; } = null!;
    public AcademicYear AcademicYear { get; set; } = null!;
    public ICollection<StudentAttendance> Attendances { get; set; } = new List<StudentAttendance>();
    public ICollection<StudentResult> Results { get; set; } = new List<StudentResult>();
}
