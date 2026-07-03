using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Attendance;

namespace ScholarSync.Application.Abstractions.Services;

public interface IStaffAttendanceService
{
    Task<Result<PagedResult<StaffAttendanceDto>>> GetByFilterAsync(StaffAttendanceFilterDto filter, CancellationToken ct = default);
    Task<Result<StaffAttendanceDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<StaffAttendanceDto>> CreateAsync(CreateStaffAttendanceDto dto, CancellationToken ct = default);
    Task<Result<StaffAttendanceDto>> UpdateAsync(long id, UpdateStaffAttendanceDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
