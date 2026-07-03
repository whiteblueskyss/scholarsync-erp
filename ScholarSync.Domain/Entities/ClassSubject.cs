namespace ScholarSync.Domain.Entities;

public class ClassSubject : BaseEntity
{
    public long ClassId { get; set; }
    public long SubjectId { get; set; }

    public int WeeklyPeriods { get; set; }

    public SchoolClass SchoolClass { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
}
