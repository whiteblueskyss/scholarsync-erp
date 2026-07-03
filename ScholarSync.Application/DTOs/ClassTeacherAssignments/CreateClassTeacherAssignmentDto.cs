namespace ScholarSync.Application.DTOs.ClassTeacherAssignments;

public class CreateClassTeacherAssignmentDto
{
    public long TeacherId { get; set; }
    public long ClassSectionId { get; set; }
    public long AcademicYearId { get; set; }
    public DateOnly AssignedDate { get; set; }
}
