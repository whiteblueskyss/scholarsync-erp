using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.TeacherClassSubjects;

namespace ScholarSync.Application.Abstractions.Services;

public interface ITeacherClassSubjectService
{
    Task<Result<IEnumerable<TeacherClassSubjectDto>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<TeacherClassSubjectDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<IEnumerable<TeacherClassSubjectDto>>> GetByTeacherAsync(long teacherId, CancellationToken ct = default);
    Task<Result<IEnumerable<TeacherClassSubjectDto>>> GetBySectionAsync(long sectionId, long yearId, CancellationToken ct = default);
    Task<Result<TeacherClassSubjectDto>> CreateAsync(CreateTeacherClassSubjectDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
    Task<Result<TeacherClassSubjectDto>> ToggleStatusAsync(long id, CancellationToken ct = default);
}
