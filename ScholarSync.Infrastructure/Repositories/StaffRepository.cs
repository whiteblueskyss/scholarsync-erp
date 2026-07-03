using Microsoft.EntityFrameworkCore;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Staff;
using ScholarSync.Infrastructure.Data;
using StaffEntity = ScholarSync.Domain.Entities.Staff;

namespace ScholarSync.Infrastructure.Repositories;

public class StaffRepository : GenericRepository<StaffEntity>, IStaffRepository
{
    public StaffRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<StaffEntity?> GetByEmployeeIdAsync(string employeeId, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.EmployeeId == employeeId, ct);

    public async Task<bool> IsEmployeeIdUniqueAsync(string employeeId, long? excludeId = null, CancellationToken ct = default)
        => !await _dbSet.AnyAsync(s =>
            s.EmployeeId == employeeId && (excludeId == null || s.Id != excludeId), ct);

    public async Task<bool> IsEmailUniqueAsync(string email, long? excludeId = null, CancellationToken ct = default)
        => !await _dbSet.AnyAsync(s =>
            s.Email == email && (excludeId == null || s.Id != excludeId), ct);

    public async Task<int> GetStaffCountByYearAsync(int year, CancellationToken ct = default)
        => await _dbSet.CountAsync(s => s.JoiningDate.Year == year, ct);

    public async Task<PagedResult<StaffEntity>> GetPagedWithFiltersAsync(StaffFilterDto filter, CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.Trim().ToLower();
            query = query.Where(s =>
                s.FullName.ToLower().Contains(term) ||
                s.EmployeeId.ToLower().Contains(term) ||
                s.Email.ToLower().Contains(term) ||
                s.PhoneNumber.Contains(term) ||
                s.Designation.ToLower().Contains(term) ||
                (s.Department != null && s.Department.ToLower().Contains(term)));
        }

        if (filter.IsActive.HasValue)
            query = query.Where(s => s.IsActive == filter.IsActive.Value);

        if (filter.EmploymentType.HasValue)
            query = query.Where(s => s.EmploymentType == filter.EmploymentType.Value);

        query = query.OrderByDescending(s => s.CreatedAt);

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        return PagedResult<StaffEntity>.Create(items, totalCount, filter.PageNumber, filter.PageSize);
    }
}
