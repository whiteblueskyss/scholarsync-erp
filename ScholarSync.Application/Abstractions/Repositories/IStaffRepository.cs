using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Staff;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Abstractions.Repositories;

public interface IStaffRepository : IGenericRepository<ScholarSync.Domain.Entities.Staff>
{
    Task<ScholarSync.Domain.Entities.Staff?> GetByEmployeeIdAsync(string employeeId, CancellationToken ct = default);
    Task<bool> IsEmployeeIdUniqueAsync(string employeeId, long? excludeId = null, CancellationToken ct = default);
    Task<bool> IsEmailUniqueAsync(string email, long? excludeId = null, CancellationToken ct = default);
    Task<int> GetStaffCountByYearAsync(int year, CancellationToken ct = default);
    Task<PagedResult<ScholarSync.Domain.Entities.Staff>> GetPagedWithFiltersAsync(StaffFilterDto filter, CancellationToken ct = default);
}
