using ScholarSync.Domain.Enums;

namespace ScholarSync.Domain.Entities;

public class Exam : BaseEntity
{
    public long ExamTypeId { get; set; }
    public long AcademicYearId { get; set; }

    public string Name { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public ExamStatus Status { get; set; } = ExamStatus.Scheduled;
    public bool IsResultPublished { get; set; }

    public ExamType ExamType { get; set; } = null!;
    public AcademicYear AcademicYear { get; set; } = null!;
    public ICollection<ExamSchedule> Schedules { get; set; } = new List<ExamSchedule>();
}
