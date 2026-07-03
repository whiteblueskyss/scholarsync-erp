using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.ClassSubjects;

namespace ScholarSync.Application.Abstractions.Services;

public interface IClassSubjectService
{
    Task<Result<IEnumerable<ClassSubjectDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<ClassSubjectDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<IEnumerable<ClassSubjectDto>>> GetByClassIdAsync(long classId, CancellationToken ct = default);
    Task<Result<ClassSubjectDto>> CreateAsync(CreateClassSubjectDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
