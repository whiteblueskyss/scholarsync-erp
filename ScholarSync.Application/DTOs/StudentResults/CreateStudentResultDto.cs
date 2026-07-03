namespace ScholarSync.Application.DTOs.StudentResults;

public class CreateStudentResultDto
{
    public long StudentEnrollmentId { get; set; }
    public long ExamScheduleId { get; set; }
    public decimal? MarksObtained { get; set; }
    public bool IsAbsent { get; set; }
    public string? Remarks { get; set; }
}
