namespace ScholarSync.Application.DTOs.Enrollments;

public class CreateEnrollmentDto
{
    public long StudentId { get; set; }
    public long ClassSectionId { get; set; }
    public long AcademicYearId { get; set; }
    public string RollNumber { get; set; } = null!;
    public DateOnly EnrollmentDate { get; set; }
}
