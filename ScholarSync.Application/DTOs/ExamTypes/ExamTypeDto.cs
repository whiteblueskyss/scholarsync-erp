namespace ScholarSync.Application.DTOs.ExamTypes;

public class ExamTypeDto
{
    public long Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal? TotalMarksWeightage { get; set; }
}
