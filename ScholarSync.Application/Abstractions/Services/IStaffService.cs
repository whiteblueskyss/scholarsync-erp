using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Staff;

namespace ScholarSync.Application.Abstractions.Services;

public interface IStaffService
{
    Task<Result<PagedResult<StaffDto>>> GetAllAsync(StaffFilterDto filter, CancellationToken ct = default);
    Task<Result<StaffDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<StaffDto>> GetByEmployeeIdAsync(string employeeId, CancellationToken ct = default);
    Task<Result<StaffDto>> CreateAsync(CreateStaffDto dto, CancellationToken ct = default);
    Task<Result<StaffDto>> UpdateAsync(long id, UpdateStaffDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
    Task<Result<StaffDto>> ToggleStatusAsync(long id, CancellationToken ct = default);
}
