namespace ScholarSync.Application.DTOs.Enrollments;

public class EnrollmentDto
{
    public long Id { get; set; }
    public long StudentId { get; set; }
    public string StudentName { get; set; } = null!;
    public string StudentCode { get; set; } = null!;
    public long ClassSectionId { get; set; }
    public string ClassName { get; set; } = null!;
    public string SectionName { get; set; } = null!;
    public long AcademicYearId { get; set; }
    public string AcademicYearName { get; set; } = null!;
    public string RollNumber { get; set; } = null!;
    public DateOnly EnrollmentDate { get; set; }
    public bool IsActive { get; set; }
}
