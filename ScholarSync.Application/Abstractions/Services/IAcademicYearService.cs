using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.AcademicYears;

namespace ScholarSync.Application.Abstractions.Services;

public interface IAcademicYearService
{
    Task<Result<IEnumerable<AcademicYearDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<AcademicYearDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<AcademicYearDto>> GetActiveAsync(CancellationToken ct = default);
    Task<Result<AcademicYearDto>> CreateAsync(CreateAcademicYearDto dto, CancellationToken ct = default);
    Task<Result<AcademicYearDto>> UpdateAsync(long id, UpdateAcademicYearDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
    Task<Result<AcademicYearDto>> SetActiveAsync(long id, CancellationToken ct = default);
}
