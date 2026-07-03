namespace ScholarSync.Application.DTOs.ExamSchedules;

public class CreateExamScheduleDto
{
    public long ExamId { get; set; }
    public long ClassSectionId { get; set; }
    public long SubjectId { get; set; }
    public DateOnly ExamDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public decimal TotalMarks { get; set; }
    public decimal PassMarks { get; set; }
    public string? Venue { get; set; }
}
