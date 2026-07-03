using ScholarSync.Application.Common;
using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Attendance;

public record CreateStaffAttendanceDto(
    long StaffId,
    DateOnly Date,
    AttendanceStatus Status,
    string? Remarks);

public record UpdateStaffAttendanceDto(
    AttendanceStatus Status,
    string? Remarks);

public class StaffAttendanceDto
{
    public long Id { get; set; }
    public long StaffId { get; set; }
    public string? StaffName { get; set; }
    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Remarks { get; set; }
}

public class StaffAttendanceFilterDto : PaginationParams
{
    public long? StaffId { get; set; }
    public DateOnly? DateFrom { get; set; }
    public DateOnly? DateTo { get; set; }
    public AttendanceStatus? Status { get; set; }
}
