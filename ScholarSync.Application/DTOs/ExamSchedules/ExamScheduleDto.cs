namespace ScholarSync.Application.DTOs.ExamSchedules;

public class ExamScheduleDto
{
    public long Id { get; set; }
    public long ExamId { get; set; }
    public string ExamName { get; set; } = null!;
    public long ClassSectionId { get; set; }
    public string SectionName { get; set; } = null!;
    public long SubjectId { get; set; }
    public string SubjectName { get; set; } = null!;
    public DateOnly ExamDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public decimal TotalMarks { get; set; }
    public decimal PassMarks { get; set; }
    public string? Venue { get; set; }
}
