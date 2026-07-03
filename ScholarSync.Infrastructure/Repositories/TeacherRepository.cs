using Microsoft.EntityFrameworkCore;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Teachers;
using ScholarSync.Domain.Entities;
using ScholarSync.Infrastructure.Data;

namespace ScholarSync.Infrastructure.Repositories;

public class TeacherRepository : GenericRepository<Teacher>, ITeacherRepository
{
    public TeacherRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Teacher?> GetByEmployeeIdAsync(string employeeId, CancellationToken ct = default)
        => await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.EmployeeId == employeeId, ct);

    public async Task<bool> IsEmployeeIdUniqueAsync(string employeeId, long? excludeId = null, CancellationToken ct = default)
        => !await _dbSet.AnyAsync(t =>
            t.EmployeeId == employeeId && (excludeId == null || t.Id != excludeId), ct);

    public async Task<bool> IsEmailUniqueAsync(string email, long? excludeId = null, CancellationToken ct = default)
        => !await _dbSet.AnyAsync(t =>
            t.Email == email && (excludeId == null || t.Id != excludeId), ct);

    public async Task<int> GetTeacherCountByYearAsync(int year, CancellationToken ct = default)
        => await _dbSet.CountAsync(t => t.JoiningDate.Year == year, ct);

    public async Task<PagedResult<Teacher>> GetPagedWithFiltersAsync(TeacherFilterDto filter, CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.Trim().ToLower();
            query = query.Where(t =>
                t.FullName.ToLower().Contains(term) ||
                t.EmployeeId.ToLower().Contains(term) ||
                t.Email.ToLower().Contains(term) ||
                t.PhoneNumber.Contains(term) ||
                t.Designation.ToLower().Contains(term));
        }

        if (filter.IsActive.HasValue)
            query = query.Where(t => t.IsActive == filter.IsActive.Value);

        if (filter.EmploymentType.HasValue)
            query = query.Where(t => t.EmploymentType == filter.EmploymentType.Value);

        query = query.OrderByDescending(t => t.CreatedAt);

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        return PagedResult<Teacher>.Create(items, totalCount, filter.PageNumber, filter.PageSize);
    }
}
