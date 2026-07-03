using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.SchoolClasses;

namespace ScholarSync.Application.Abstractions.Services;

public interface ISchoolClassService
{
    Task<Result<IEnumerable<SchoolClassDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<SchoolClassDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<SchoolClassDto>> CreateAsync(CreateSchoolClassDto dto, CancellationToken ct = default);
    Task<Result<SchoolClassDto>> UpdateAsync(long id, UpdateSchoolClassDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
