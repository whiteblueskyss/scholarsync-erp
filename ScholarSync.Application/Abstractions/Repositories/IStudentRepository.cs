using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Students;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Abstractions.Repositories;

public interface IStudentRepository : IGenericRepository<Student>
{
    Task<Student?> GetByStudentIdAsync(string studentId, CancellationToken ct = default);
    Task<Student?> GetWithDetailsAsync(long id, CancellationToken ct = default);
    Task<bool> IsStudentIdUniqueAsync(string studentId, long? excludeId = null, CancellationToken ct = default);
    Task<bool> IsEmailUniqueAsync(string email, long? excludeId = null, CancellationToken ct = default);
    Task<int> GetStudentCountByYearAsync(int year, CancellationToken ct = default);
    Task<PagedResult<Student>> GetPagedWithFiltersAsync(StudentFilterDto filter, CancellationToken ct = default);
}
