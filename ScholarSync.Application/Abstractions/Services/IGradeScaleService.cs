using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.GradeScales;

namespace ScholarSync.Application.Abstractions.Services;

public interface IGradeScaleService
{
    Task<Result<IEnumerable<GradeScaleDto>>> GetAllAsync(long? academicYearId = null, CancellationToken ct = default);
    Task<Result<GradeScaleDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<GradeScaleDto>> CreateAsync(CreateGradeScaleDto dto, CancellationToken ct = default);
    Task<Result<GradeScaleDto>> UpdateAsync(long id, UpdateGradeScaleDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
