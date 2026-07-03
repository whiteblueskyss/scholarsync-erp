namespace ScholarSync.Application.DTOs.ClassSubjects;

public class ClassSubjectDto
{
    public long Id { get; set; }
    public long ClassId { get; set; }
    public string ClassName { get; set; } = null!;
    public long SubjectId { get; set; }
    public string SubjectName { get; set; } = null!;
    public int WeeklyPeriods { get; set; }
}
