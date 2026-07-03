using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Enrollments;

namespace ScholarSync.Application.Abstractions.Services;

public interface IStudentEnrollmentService
{
    Task<Result<IEnumerable<EnrollmentDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<EnrollmentDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<IEnumerable<EnrollmentDto>>> GetByStudentAsync(long studentId, CancellationToken ct = default);
    Task<Result<IEnumerable<EnrollmentDto>>> GetBySectionAsync(long classSectionId, long academicYearId, CancellationToken ct = default);
    Task<Result<EnrollmentDto>> CreateAsync(CreateEnrollmentDto dto, CancellationToken ct = default);
    Task<Result<EnrollmentDto>> UpdateAsync(long id, UpdateEnrollmentDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
