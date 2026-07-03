using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.ExamSchedules;

namespace ScholarSync.Application.Abstractions.Services;

public interface IExamScheduleService
{
    Task<Result<IEnumerable<ExamScheduleDto>>> GetByExamAsync(long examId, CancellationToken ct = default);
    Task<Result<IEnumerable<ExamScheduleDto>>> GetBySectionAsync(long sectionId, long examId, CancellationToken ct = default);
    Task<Result<ExamScheduleDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<ExamScheduleDto>> CreateAsync(CreateExamScheduleDto dto, CancellationToken ct = default);
    Task<Result<ExamScheduleDto>> UpdateAsync(long id, UpdateExamScheduleDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
