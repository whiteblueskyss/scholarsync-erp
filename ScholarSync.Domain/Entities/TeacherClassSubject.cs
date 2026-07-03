namespace ScholarSync.Domain.Entities;

public class TeacherClassSubject : BaseEntity
{
    public long TeacherId { get; set; }
    public long ClassSectionId { get; set; }
    public long SubjectId { get; set; }
    public long AcademicYearId { get; set; }

    public bool IsActive { get; set; } = true;

    public Teacher Teacher { get; set; } = null!;
    public ClassSection ClassSection { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
    public AcademicYear AcademicYear { get; set; } = null!;
}
