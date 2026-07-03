using ScholarSync.Domain.Enums;

namespace ScholarSync.Domain.Entities;

public class TeacherAttendance : BaseEntity
{
    public long TeacherId { get; set; }

    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Remarks { get; set; }

    public Teacher Teacher { get; set; } = null!;
}
