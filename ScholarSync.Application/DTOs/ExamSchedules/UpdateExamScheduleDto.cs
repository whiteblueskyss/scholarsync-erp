namespace ScholarSync.Application.DTOs.ExamSchedules;

public class UpdateExamScheduleDto
{
    public DateOnly ExamDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public decimal TotalMarks { get; set; }
    public decimal PassMarks { get; set; }
    public string? Venue { get; set; }
}
