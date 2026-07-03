namespace ScholarSync.Application.DTOs.StudentResults;

public class UpdateStudentResultDto
{
    public decimal? MarksObtained { get; set; }
    public string? Grade { get; set; }
    public decimal? GradePoint { get; set; }
    public bool IsAbsent { get; set; }
    public string? Remarks { get; set; }
}
