using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Attendance;

namespace ScholarSync.Application.Abstractions.Services;

public interface IStudentAttendanceService
{
    Task<Result<PagedResult<StudentAttendanceDto>>> GetByFilterAsync(AttendanceFilterDto filter, CancellationToken ct = default);
    Task<Result<StudentAttendanceDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<StudentAttendanceDto>> CreateAsync(CreateStudentAttendanceDto dto, CancellationToken ct = default);
    Task<Result<IEnumerable<StudentAttendanceDto>>> BulkCreateAsync(BulkStudentAttendanceDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
