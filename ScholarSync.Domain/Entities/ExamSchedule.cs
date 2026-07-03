namespace ScholarSync.Domain.Entities;

public class ExamSchedule : BaseEntity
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

    public Exam Exam { get; set; } = null!;
    public ClassSection ClassSection { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
    public ICollection<StudentResult> Results { get; set; } = new List<StudentResult>();
}
