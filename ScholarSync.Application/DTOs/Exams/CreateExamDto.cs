namespace ScholarSync.Application.DTOs.Exams;

public class CreateExamDto
{
    public long ExamTypeId { get; set; }
    public long AcademicYearId { get; set; }
    public string Name { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
