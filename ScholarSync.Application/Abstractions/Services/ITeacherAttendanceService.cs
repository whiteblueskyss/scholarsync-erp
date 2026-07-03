using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Attendance;

namespace ScholarSync.Application.Abstractions.Services;

public interface ITeacherAttendanceService
{
    Task<Result<PagedResult<TeacherAttendanceDto>>> GetByFilterAsync(TeacherAttendanceFilterDto filter, CancellationToken ct = default);
    Task<Result<TeacherAttendanceDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<TeacherAttendanceDto>> CreateAsync(CreateTeacherAttendanceDto dto, CancellationToken ct = default);
    Task<Result<TeacherAttendanceDto>> UpdateAsync(long id, UpdateTeacherAttendanceDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
