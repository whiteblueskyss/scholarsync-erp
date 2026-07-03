using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Notices;

namespace ScholarSync.Application.Abstractions.Services;

public interface INoticeService
{
    Task<Result<PagedResult<NoticeDto>>> GetAllAsync(NoticeFilterDto filter, CancellationToken ct = default);
    Task<Result<NoticeDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<PagedResult<NoticeDto>>> GetActiveAsync(NoticeFilterDto filter, CancellationToken ct = default);
    Task<Result<NoticeDto>> CreateAsync(CreateNoticeDto dto, CancellationToken ct = default);
    Task<Result<NoticeDto>> UpdateAsync(long id, UpdateNoticeDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
}
