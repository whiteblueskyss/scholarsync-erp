namespace ScholarSync.Application.DTOs.ClassTeacherAssignments;

public class ClassTeacherAssignmentDto
{
    public long Id { get; set; }
    public long TeacherId { get; set; }
    public string TeacherName { get; set; } = null!;
    public long ClassSectionId { get; set; }
    public string ClassName { get; set; } = null!;
    public string SectionName { get; set; } = null!;
    public long AcademicYearId { get; set; }
    public string AcademicYearName { get; set; } = null!;
    public DateOnly AssignedDate { get; set; }
}
