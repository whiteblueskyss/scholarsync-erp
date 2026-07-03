namespace ScholarSync.Application.DTOs.ClassSubjects;

public class CreateClassSubjectDto
{
    public long ClassId { get; set; }
    public long SubjectId { get; set; }
    public int WeeklyPeriods { get; set; }
}
