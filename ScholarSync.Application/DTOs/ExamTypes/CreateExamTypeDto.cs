namespace ScholarSync.Application.DTOs.ExamTypes;

public class CreateExamTypeDto
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal? TotalMarksWeightage { get; set; }
}
