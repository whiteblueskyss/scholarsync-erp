using Microsoft.EntityFrameworkCore;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Students;
using ScholarSync.Domain.Entities;
using ScholarSync.Infrastructure.Data;

namespace ScholarSync.Infrastructure.Repositories;

public class StudentRepository : GenericRepository<Student>, IStudentRepository
{
    public StudentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Student?> GetByStudentIdAsync(string studentId, CancellationToken ct = default)
        => await _dbSet
            .Include(s => s.Guardians)
            .FirstOrDefaultAsync(s => s.StudentId == studentId, ct);

    public async Task<Student?> GetWithDetailsAsync(long id, CancellationToken ct = default)
        => await _dbSet
            .Include(s => s.Guardians)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<bool> IsStudentIdUniqueAsync(string studentId, long? excludeId = null, CancellationToken ct = default)
        => !await _dbSet.AnyAsync(s =>
            s.StudentId == studentId && (excludeId == null || s.Id != excludeId), ct);

    public async Task<bool> IsEmailUniqueAsync(string email, long? excludeId = null, CancellationToken ct = default)
        => !await _dbSet.AnyAsync(s =>
            s.Email == email && (excludeId == null || s.Id != excludeId), ct);

    public async Task<int> GetStudentCountByYearAsync(int year, CancellationToken ct = default)
        => await _dbSet.CountAsync(s => s.AdmissionDate.Year == year, ct);

    public async Task<PagedResult<Student>> GetPagedWithFiltersAsync(StudentFilterDto filter, CancellationToken ct = default)
    {
        var query = _dbSet
            .Include(s => s.Guardians)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.Trim().ToLower();
            query = query.Where(s =>
                s.FullName.ToLower().Contains(term) ||
                s.StudentId.ToLower().Contains(term) ||
                (s.Email != null && s.Email.ToLower().Contains(term)) ||
                (s.PhoneNumber != null && s.PhoneNumber.Contains(term)));
        }

        if (filter.IsActive.HasValue)
            query = query.Where(s => s.IsActive == filter.IsActive.Value);

        if (filter.Gender.HasValue)
            query = query.Where(s => s.Gender == filter.Gender.Value);

        if (filter.AdmissionDateFrom.HasValue)
            query = query.Where(s => s.AdmissionDate >= filter.AdmissionDateFrom.Value);

        if (filter.AdmissionDateTo.HasValue)
            query = query.Where(s => s.AdmissionDate <= filter.AdmissionDateTo.Value);

        query = filter.SortBy?.ToLower() switch
        {
            "name" => filter.SortDescending
                ? query.OrderByDescending(s => s.FullName)
                : query.OrderBy(s => s.FullName),
            "admissiondate" => filter.SortDescending
                ? query.OrderByDescending(s => s.AdmissionDate)
                : query.OrderBy(s => s.AdmissionDate),
            "studentid" => filter.SortDescending
                ? query.OrderByDescending(s => s.StudentId)
                : query.OrderBy(s => s.StudentId),
            _ => query.OrderByDescending(s => s.CreatedAt)
        };

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        return PagedResult<Student>.Create(items, totalCount, filter.PageNumber, filter.PageSize);
    }
}
