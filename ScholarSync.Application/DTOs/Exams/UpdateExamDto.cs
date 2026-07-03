namespace ScholarSync.Application.DTOs.Exams;

public class UpdateExamDto
{
    public string Name { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
