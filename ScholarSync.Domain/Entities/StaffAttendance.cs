using ScholarSync.Domain.Enums;

namespace ScholarSync.Domain.Entities;

public class StaffAttendance : BaseEntity
{
    public long StaffId { get; set; }

    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Remarks { get; set; }

    public Staff Staff { get; set; } = null!;
}
