using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.ExamTypes;

namespace ScholarSync.Application.Abstractions.Services;

public interface IExamTypeService
{
    Task<Result<IEnumerable<ExamTypeDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<ExamTypeDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<ExamTypeDto>> CreateAsync(CreateExamTypeDto dto, CancellationToken ct = default);
    Task<Result<ExamTypeDto>> UpdateAsync(long id, UpdateExamTypeDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
