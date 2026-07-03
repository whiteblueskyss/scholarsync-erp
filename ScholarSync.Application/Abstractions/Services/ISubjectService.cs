using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Subjects;

namespace ScholarSync.Application.Abstractions.Services;

public interface ISubjectService
{
    Task<Result<IEnumerable<SubjectDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<SubjectDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<SubjectDto>> CreateAsync(CreateSubjectDto dto, CancellationToken ct = default);
    Task<Result<SubjectDto>> UpdateAsync(long id, UpdateSubjectDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
