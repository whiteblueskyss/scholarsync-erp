using ScholarSync.Application.Common;
using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Attendance;

public record CreateTeacherAttendanceDto(
    long TeacherId,
    DateOnly Date,
    AttendanceStatus Status,
    string? Remarks);

public record UpdateTeacherAttendanceDto(
    AttendanceStatus Status,
    string? Remarks);

public class TeacherAttendanceDto
{
    public long Id { get; set; }
    public long TeacherId { get; set; }
    public string? TeacherName { get; set; }
    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Remarks { get; set; }
}

public class TeacherAttendanceFilterDto : PaginationParams
{
    public long? TeacherId { get; set; }
    public DateOnly? DateFrom { get; set; }
    public DateOnly? DateTo { get; set; }
    public AttendanceStatus? Status { get; set; }
}
