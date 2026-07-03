namespace ScholarSync.Application.DTOs.TeacherClassSubjects;

public class CreateTeacherClassSubjectDto
{
    public long TeacherId { get; set; }
    public long ClassSectionId { get; set; }
    public long SubjectId { get; set; }
    public long AcademicYearId { get; set; }
}
