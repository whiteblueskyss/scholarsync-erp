using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Teachers;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Abstractions.Repositories;

public interface ITeacherRepository : IGenericRepository<Teacher>
{
    Task<Teacher?> GetByEmployeeIdAsync(string employeeId, CancellationToken ct = default);
    Task<bool> IsEmployeeIdUniqueAsync(string employeeId, long? excludeId = null, CancellationToken ct = default);
    Task<bool> IsEmailUniqueAsync(string email, long? excludeId = null, CancellationToken ct = default);
    Task<int> GetTeacherCountByYearAsync(int year, CancellationToken ct = default);
    Task<PagedResult<Teacher>> GetPagedWithFiltersAsync(TeacherFilterDto filter, CancellationToken ct = default);
}
