using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Students;

namespace ScholarSync.Application.Abstractions.Services;

public interface IStudentService
{
    Task<Result<PagedResult<StudentDto>>> GetAllAsync(StudentFilterDto filter, CancellationToken ct = default);
    Task<Result<StudentDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<StudentDto>> GetByStudentIdAsync(string studentId, CancellationToken ct = default);
    Task<Result<StudentDto>> CreateAsync(CreateStudentDto dto, CancellationToken ct = default);
    Task<Result<StudentDto>> UpdateAsync(long id, UpdateStudentDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
    Task<Result<StudentDto>> ToggleStatusAsync(long id, CancellationToken ct = default);
}
