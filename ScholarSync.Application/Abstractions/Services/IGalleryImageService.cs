using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Gallery;

namespace ScholarSync.Application.Abstractions.Services;

public interface IGalleryImageService
{
    Task<Result<IEnumerable<GalleryImageDto>>> GetByCategoryAsync(long categoryId, bool publishedOnly, CancellationToken ct = default);
    Task<Result<GalleryImageDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<Result<GalleryImageDto>> CreateAsync(CreateGalleryImageDto dto, CancellationToken ct = default);
    Task<Result<GalleryImageDto>> UpdateAsync(long id, UpdateGalleryImageDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(long id, CancellationToken ct = default);
    Task<Result<GalleryImageDto>> TogglePublishAsync(long id, CancellationToken ct = default);
}
