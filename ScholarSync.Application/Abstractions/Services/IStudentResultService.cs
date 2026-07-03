using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.StudentResults;

namespace ScholarSync.Application.Abstractions.Services;

public interface IStudentResultService
{
    Task<Result<IEnumerable<StudentResultDto>>> GetByEnrollmentAsync(long enrollmentId, CancellationToken ct = default);
    Task<Result<IEnumerable<StudentResultDto>>> GetByScheduleAsync(long scheduleId, CancellationToken ct = default);
    Task<Result<StudentResultDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<StudentResultDto>> CreateAsync(CreateStudentResultDto dto, CancellationToken ct = default);
    Task<Result<StudentResultDto>> UpdateAsync(long id, UpdateStudentResultDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
