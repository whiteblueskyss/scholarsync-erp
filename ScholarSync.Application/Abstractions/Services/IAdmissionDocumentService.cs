using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Admissions;

namespace ScholarSync.Application.Abstractions.Services;

public interface IAdmissionDocumentService
{
    Task<Result<IEnumerable<AdmissionDocumentDto>>> GetByApplicationAsync(long applicationId, CancellationToken ct = default);
    Task<Result<AdmissionDocumentDto>> CreateAsync(CreateAdmissionDocumentDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
