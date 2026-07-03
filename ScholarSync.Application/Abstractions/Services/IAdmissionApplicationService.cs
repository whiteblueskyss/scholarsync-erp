using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Admissions;

namespace ScholarSync.Application.Abstractions.Services;

public interface IAdmissionApplicationService
{
    Task<Result<PagedResult<AdmissionApplicationDto>>> GetAllAsync(AdmissionApplicationFilterDto filter, CancellationToken ct = default);
    Task<Result<AdmissionApplicationDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<AdmissionApplicationDto>> GetByApplicationNumberAsync(string applicationNumber, CancellationToken ct = default);
    Task<Result<AdmissionApplicationDto>> CreateAsync(CreateAdmissionApplicationDto dto, CancellationToken ct = default);
    Task<Result<AdmissionApplicationDto>> UpdateStatusAsync(long id, UpdateAdmissionStatusDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
