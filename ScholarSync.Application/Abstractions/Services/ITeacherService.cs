using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Teachers;

namespace ScholarSync.Application.Abstractions.Services;

public interface ITeacherService
{
    Task<Result<PagedResult<TeacherDto>>> GetAllAsync(TeacherFilterDto filter, CancellationToken ct = default);
    Task<Result<TeacherDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<TeacherDto>> GetByEmployeeIdAsync(string employeeId, CancellationToken ct = default);
    Task<Result<TeacherDto>> CreateAsync(CreateTeacherDto dto, CancellationToken ct = default);
    Task<Result<TeacherDto>> UpdateAsync(long id, UpdateTeacherDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
    Task<Result<TeacherDto>> ToggleStatusAsync(long id, CancellationToken ct = default);
}
