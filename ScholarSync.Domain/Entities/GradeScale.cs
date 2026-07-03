namespace ScholarSync.Domain.Entities;

public class GradeScale : BaseEntity
{
    public long? AcademicYearId { get; set; }

    public string GradeLetter { get; set; } = null!;
    public decimal MinPercentage { get; set; }
    public decimal MaxPercentage { get; set; }
    public decimal GradePoint { get; set; }
    public string? Description { get; set; }

    public AcademicYear? AcademicYear { get; set; }
}
