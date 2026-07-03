namespace ScholarSync.Domain.Entities;

public class ClassTeacherAssignment : BaseEntity
{
    public long TeacherId { get; set; }
    public long ClassSectionId { get; set; }
    public long AcademicYearId { get; set; }

    public DateOnly AssignedDate { get; set; }

    public Teacher Teacher { get; set; } = null!;
    public ClassSection ClassSection { get; set; } = null!;
    public AcademicYear AcademicYear { get; set; } = null!;
}
