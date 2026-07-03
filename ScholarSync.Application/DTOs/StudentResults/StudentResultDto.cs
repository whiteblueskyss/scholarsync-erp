namespace ScholarSync.Application.DTOs.StudentResults;

public class StudentResultDto
{
    public long Id { get; set; }
    public string StudentName { get; set; } = null!;
    public string SubjectName { get; set; } = null!;
    public string ExamName { get; set; } = null!;
    public decimal? MarksObtained { get; set; }
    public string? Grade { get; set; }
    public decimal? GradePoint { get; set; }
    public bool IsAbsent { get; set; }
    public bool IsPublished { get; set; }
    public string? Remarks { get; set; }
}
