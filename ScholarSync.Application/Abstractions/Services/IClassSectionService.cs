using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.ClassSections;

namespace ScholarSync.Application.Abstractions.Services;

public interface IClassSectionService
{
    Task<Result<IEnumerable<ClassSectionDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<ClassSectionDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<IEnumerable<ClassSectionDto>>> GetByClassIdAsync(long classId, CancellationToken ct = default);
    Task<Result<ClassSectionDto>> CreateAsync(CreateClassSectionDto dto, CancellationToken ct = default);
    Task<Result<ClassSectionDto>> UpdateAsync(long id, UpdateClassSectionDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
