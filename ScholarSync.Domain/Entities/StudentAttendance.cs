using ScholarSync.Domain.Enums;

namespace ScholarSync.Domain.Entities;

public class StudentAttendance : BaseEntity
{
    public long StudentEnrollmentId { get; set; }
    public long ClassSectionId { get; set; }
    public long? RecordedByTeacherId { get; set; }

    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Remarks { get; set; }

    public StudentEnrollment StudentEnrollment { get; set; } = null!;
    public ClassSection ClassSection { get; set; } = null!;
    public Teacher? RecordedByTeacher { get; set; }
}
