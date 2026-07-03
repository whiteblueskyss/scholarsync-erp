namespace ScholarSync.Application.DTOs.GradeScales;

public class GradeScaleDto
{
    public long Id { get; set; }
    public long? AcademicYearId { get; set; }
    public string GradeLetter { get; set; } = null!;
    public decimal MinPercentage { get; set; }
    public decimal MaxPercentage { get; set; }
    public decimal GradePoint { get; set; }
    public string? Description { get; set; }
}
