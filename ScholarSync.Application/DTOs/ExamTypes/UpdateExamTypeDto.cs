namespace ScholarSync.Application.DTOs.ExamTypes;

public class UpdateExamTypeDto
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal? TotalMarksWeightage { get; set; }
}
