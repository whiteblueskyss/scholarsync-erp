using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Gallery;

namespace ScholarSync.Application.Abstractions.Services;

public interface IGalleryCategoryService
{
    Task<Result<IEnumerable<GalleryCategoryDto>>> GetAllAsync(bool publishedOnly, CancellationToken ct = default);
    Task<Result<GalleryCategoryDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<GalleryCategoryDto>> CreateAsync(CreateGalleryCategoryDto dto, CancellationToken ct = default);
    Task<Result<GalleryCategoryDto>> UpdateAsync(long id, UpdateGalleryCategoryDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
    Task<Result<GalleryCategoryDto>> TogglePublishAsync(long id, CancellationToken ct = default);
}
