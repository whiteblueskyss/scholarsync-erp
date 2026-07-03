namespace ScholarSync.Domain.Entities;

public class StudentResult : BaseEntity
{
    public long StudentEnrollmentId { get; set; }
    public long ExamScheduleId { get; set; }

    public decimal? MarksObtained { get; set; }
    public string? Grade { get; set; }
    public decimal? GradePoint { get; set; }
    public string? Remarks { get; set; }
    public bool IsAbsent { get; set; }
    public bool IsPublished { get; set; }

    public StudentEnrollment StudentEnrollment { get; set; } = null!;
    public ExamSchedule ExamSchedule { get; set; } = null!;
}
