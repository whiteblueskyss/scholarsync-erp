using ScholarSync.Application.Common;
using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.DTOs.Attendance;

public record CreateStudentAttendanceDto(
    long StudentEnrollmentId,
    long ClassSectionId,
    DateOnly Date,
    AttendanceStatus Status,
    string? Remarks);

public record StudentAttendanceItemDto(
    long StudentEnrollmentId,
    AttendanceStatus Status,
    string? Remarks);

public record BulkStudentAttendanceDto(
    long ClassSectionId,
    DateOnly Date,
    List<StudentAttendanceItemDto> Items);

public class StudentAttendanceDto
{
    public long Id { get; set; }
    public long StudentEnrollmentId { get; set; }
    public long ClassSectionId { get; set; }
    public long? RecordedByTeacherId { get; set; }
    public string? StudentName { get; set; }
    public string? RecordedByTeacherName { get; set; }
    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Remarks { get; set; }
}

public class AttendanceFilterDto : PaginationParams
{
    public long? ClassSectionId { get; set; }
    public DateOnly? DateFrom { get; set; }
    public DateOnly? DateTo { get; set; }
    public long? StudentEnrollmentId { get; set; }
    public AttendanceStatus? Status { get; set; }
}
