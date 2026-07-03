using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.ClassTeacherAssignments;

namespace ScholarSync.Application.Abstractions.Services;

public interface IClassTeacherAssignmentService
{
    Task<Result<IEnumerable<ClassTeacherAssignmentDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<ClassTeacherAssignmentDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<IEnumerable<ClassTeacherAssignmentDto>>> GetBySectionAsync(long sectionId, long yearId, CancellationToken ct = default);
    Task<Result<IEnumerable<ClassTeacherAssignmentDto>>> GetByTeacherAsync(long teacherId, CancellationToken ct = default);
    Task<Result<ClassTeacherAssignmentDto>> CreateAsync(CreateClassTeacherAssignmentDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
