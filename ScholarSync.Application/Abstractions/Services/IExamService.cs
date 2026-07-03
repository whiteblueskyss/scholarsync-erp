using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Exams;
using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.Abstractions.Services;

public interface IExamService
{
    Task<Result<IEnumerable<ExamDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<ExamDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<IEnumerable<ExamDto>>> GetByAcademicYearAsync(long yearId, CancellationToken ct = default);
    Task<Result<ExamDto>> CreateAsync(CreateExamDto dto, CancellationToken ct = default);
    Task<Result<ExamDto>> UpdateAsync(long id, UpdateExamDto dto, CancellationToken ct = default);
    Task<Result<ExamDto>> UpdateStatusAsync(long id, ExamStatus status, CancellationToken ct = default);
    Task<Result<ExamDto>> PublishResultsAsync(long id, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
