namespace ScholarSync.Application.DTOs.TeacherClassSubjects;

public class TeacherClassSubjectDto
{
    public long Id { get; set; }
    public long TeacherId { get; set; }
    public string TeacherName { get; set; } = null!;
    public long ClassSectionId { get; set; }
    public string ClassName { get; set; } = null!;
    public string SectionName { get; set; } = null!;
    public long SubjectId { get; set; }
    public string SubjectName { get; set; } = null!;
    public long AcademicYearId { get; set; }
    public string AcademicYearName { get; set; } = null!;
    public bool IsActive { get; set; }
}
