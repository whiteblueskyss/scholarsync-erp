using FluentValidation;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.Gallery;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class GalleryImageService : IGalleryImageService
{
    private readonly IGenericRepository<GalleryImage> _imageRepository;
    private readonly IGenericRepository<GalleryCategory> _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateGalleryImageDto> _createValidator;
    private readonly IValidator<UpdateGalleryImageDto> _updateValidator;
    private readonly ILogger<GalleryImageService> _logger;

    public GalleryImageService(
        IGenericRepository<GalleryImage> imageRepository,
        IGenericRepository<GalleryCategory> categoryRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateGalleryImageDto> createValidator,
        IValidator<UpdateGalleryImageDto> updateValidator,
        ILogger<GalleryImageService> logger)
    {
        _imageRepository = imageRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<GalleryImageDto>>> GetByCategoryAsync(long categoryId, bool publishedOnly, CancellationToken ct = default)
    {
        var categoryExists = await _categoryRepository.ExistsAsync(categoryId, ct);
        if (!categoryExists)
            return Result<IEnumerable<GalleryImageDto>>.Failure($"Gallery category with ID '{categoryId}' was not found.", ErrorCodes.NotFound);

        IEnumerable<GalleryImage> images;
        if (publishedOnly)
            images = await _imageRepository.FindAsync(i => i.CategoryId == categoryId && i.IsPublished, ct);
        else
            images = await _imageRepository.FindAsync(i => i.CategoryId == categoryId, ct);

        var category = await _categoryRepository.GetByIdAsync(categoryId, ct);
        var categoryName = category?.Name ?? string.Empty;

        var dtos = images
            .OrderBy(i => i.DisplayOrder)
            .ThenBy(i => i.Title)
            .Select(i => MapToDto(i, categoryName))
            .ToList();

        return Result<IEnumerable<GalleryImageDto>>.Success(dtos);
    }

    public async Task<Result<GalleryImageDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var image = await _imageRepository.GetByIdAsync(id, ct);
        if (image is null)
            return Result<GalleryImageDto>.Failure($"Gallery image with ID '{id}' was not found.", ErrorCodes.NotFound);

        var category = await _categoryRepository.GetByIdAsync(image.CategoryId, ct);
        return Result<GalleryImageDto>.Success(MapToDto(image, category?.Name ?? string.Empty));
    }

    public async Task<Result<GalleryImageDto>> CreateAsync(CreateGalleryImageDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<GalleryImageDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId, ct);
        if (category is null)
            return Result<GalleryImageDto>.Failure($"Gallery category with ID '{dto.CategoryId}' was not found.", ErrorCodes.NotFound);

        var image = new GalleryImage
        {
            CategoryId = dto.CategoryId,
            Title = dto.Title,
            Description = dto.Description,
            ImageUrl = dto.ImageUrl,
            TakenDate = dto.TakenDate,
            IsPublished = dto.IsPublished,
            DisplayOrder = dto.DisplayOrder
        };

        await _imageRepository.AddAsync(image, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Gallery image created: '{Title}' in category {CategoryId}", dto.Title, dto.CategoryId);

        return Result<GalleryImageDto>.Success(MapToDto(image, category.Name));
    }

    public async Task<Result<GalleryImageDto>> UpdateAsync(long id, UpdateGalleryImageDto dto, CancellationToken ct = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<GalleryImageDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var image = await _imageRepository.GetByIdAsync(id, ct);
        if (image is null)
            return Result<GalleryImageDto>.Failure($"Gallery image with ID '{id}' was not found.", ErrorCodes.NotFound);

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId, ct);
        if (category is null)
            return Result<GalleryImageDto>.Failure($"Gallery category with ID '{dto.CategoryId}' was not found.", ErrorCodes.NotFound);

        image.CategoryId = dto.CategoryId;
        image.Title = dto.Title;
        image.Description = dto.Description;
        image.ImageUrl = dto.ImageUrl;
        image.TakenDate = dto.TakenDate;
        image.IsPublished = dto.IsPublished;
        image.DisplayOrder = dto.DisplayOrder;

        _imageRepository.Update(image);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Gallery image updated: ID {ImageId}", id);

        return Result<GalleryImageDto>.Success(MapToDto(image, category.Name));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var image = await _imageRepository.GetByIdAsync(id, ct);
        if (image is null)
            return Result.Failure($"Gallery image with ID '{id}' was not found.", ErrorCodes.NotFound);

        _imageRepository.SoftDelete(image);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Gallery image soft-deleted: ID {ImageId}", id);

        return Result.Success();
    }

    public async Task<Result<GalleryImageDto>> TogglePublishAsync(long id, CancellationToken ct = default)
    {
        var image = await _imageRepository.GetByIdAsync(id, ct);
        if (image is null)
            return Result<GalleryImageDto>.Failure($"Gallery image with ID '{id}' was not found.", ErrorCodes.NotFound);

        image.IsPublished = !image.IsPublished;

        _imageRepository.Update(image);
        await _unitOfWork.SaveChangesAsync(ct);

        var status = image.IsPublished ? "published" : "unpublished";
        _logger.LogInformation("Gallery image {Status}: ID {ImageId}", status, id);

        var category = await _categoryRepository.GetByIdAsync(image.CategoryId, ct);
        return Result<GalleryImageDto>.Success(MapToDto(image, category?.Name ?? string.Empty));
    }

    private static GalleryImageDto MapToDto(GalleryImage image, string categoryName) => new()
    {
        Id = image.Id,
        CategoryId = image.CategoryId,
        CategoryName = categoryName,
        Title = image.Title,
        Description = image.Description,
        ImageUrl = image.ImageUrl,
        TakenDate = image.TakenDate,
        IsPublished = image.IsPublished,
        DisplayOrder = image.DisplayOrder,
        CreatedAt = image.CreatedAt
    };
}
