using FluentValidation;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.Gallery;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class GalleryCategoryService : IGalleryCategoryService
{
    private readonly IGenericRepository<GalleryCategory> _categoryRepository;
    private readonly IGenericRepository<GalleryImage> _imageRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateGalleryCategoryDto> _createValidator;
    private readonly IValidator<UpdateGalleryCategoryDto> _updateValidator;
    private readonly ILogger<GalleryCategoryService> _logger;

    public GalleryCategoryService(
        IGenericRepository<GalleryCategory> categoryRepository,
        IGenericRepository<GalleryImage> imageRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateGalleryCategoryDto> createValidator,
        IValidator<UpdateGalleryCategoryDto> updateValidator,
        ILogger<GalleryCategoryService> logger)
    {
        _categoryRepository = categoryRepository;
        _imageRepository = imageRepository;
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<GalleryCategoryDto>>> GetAllAsync(bool publishedOnly, CancellationToken ct = default)
    {
        IEnumerable<GalleryCategory> categories;

        if (publishedOnly)
            categories = await _categoryRepository.FindAsync(c => c.IsPublished, ct);
        else
            categories = await _categoryRepository.GetAllAsync(ct);

        var ordered = categories.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToList();

        var dtos = new List<GalleryCategoryDto>(ordered.Count);
        foreach (var cat in ordered)
        {
            var imageCount = await _imageRepository.CountAsync(i => i.CategoryId == cat.Id, ct);
            dtos.Add(MapToDto(cat, imageCount));
        }

        return Result<IEnumerable<GalleryCategoryDto>>.Success(dtos);
    }

    public async Task<Result<GalleryCategoryDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, ct);
        if (category is null)
            return Result<GalleryCategoryDto>.Failure($"Gallery category with ID '{id}' was not found.", ErrorCodes.NotFound);

        var imageCount = await _imageRepository.CountAsync(i => i.CategoryId == id, ct);
        return Result<GalleryCategoryDto>.Success(MapToDto(category, imageCount));
    }

    public async Task<Result<GalleryCategoryDto>> CreateAsync(CreateGalleryCategoryDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<GalleryCategoryDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var nameExists = await _categoryRepository.AnyAsync(c => c.Name == dto.Name, ct);
        if (nameExists)
            return Result<GalleryCategoryDto>.Failure($"A gallery category with the name '{dto.Name}' already exists.", ErrorCodes.Conflict);

        var category = new GalleryCategory
        {
            Name = dto.Name,
            Description = dto.Description,
            CoverImageUrl = dto.CoverImageUrl,
            IsPublished = dto.IsPublished,
            DisplayOrder = dto.DisplayOrder
        };

        await _categoryRepository.AddAsync(category, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Gallery category created: '{Name}'", dto.Name);

        return Result<GalleryCategoryDto>.Success(MapToDto(category, 0));
    }

    public async Task<Result<GalleryCategoryDto>> UpdateAsync(long id, UpdateGalleryCategoryDto dto, CancellationToken ct = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<GalleryCategoryDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var category = await _categoryRepository.GetByIdAsync(id, ct);
        if (category is null)
            return Result<GalleryCategoryDto>.Failure($"Gallery category with ID '{id}' was not found.", ErrorCodes.NotFound);

        if (!string.Equals(category.Name, dto.Name, StringComparison.OrdinalIgnoreCase))
        {
            var nameExists = await _categoryRepository.AnyAsync(c => c.Name == dto.Name && c.Id != id, ct);
            if (nameExists)
                return Result<GalleryCategoryDto>.Failure($"A gallery category with the name '{dto.Name}' already exists.", ErrorCodes.Conflict);
        }

        category.Name = dto.Name;
        category.Description = dto.Description;
        category.CoverImageUrl = dto.CoverImageUrl;
        category.IsPublished = dto.IsPublished;
        category.DisplayOrder = dto.DisplayOrder;

        _categoryRepository.Update(category);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Gallery category updated: ID {CategoryId}", id);

        var imageCount = await _imageRepository.CountAsync(i => i.CategoryId == id, ct);
        return Result<GalleryCategoryDto>.Success(MapToDto(category, imageCount));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, ct);
        if (category is null)
            return Result.Failure($"Gallery category with ID '{id}' was not found.", ErrorCodes.NotFound);

        _categoryRepository.SoftDelete(category);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Gallery category soft-deleted: ID {CategoryId}", id);

        return Result.Success();
    }

    public async Task<Result<GalleryCategoryDto>> TogglePublishAsync(long id, CancellationToken ct = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, ct);
        if (category is null)
            return Result<GalleryCategoryDto>.Failure($"Gallery category with ID '{id}' was not found.", ErrorCodes.NotFound);

        category.IsPublished = !category.IsPublished;

        _categoryRepository.Update(category);
        await _unitOfWork.SaveChangesAsync(ct);

        var status = category.IsPublished ? "published" : "unpublished";
        _logger.LogInformation("Gallery category {Status}: ID {CategoryId}", status, id);

        var imageCount = await _imageRepository.CountAsync(i => i.CategoryId == id, ct);
        return Result<GalleryCategoryDto>.Success(MapToDto(category, imageCount));
    }

    private static GalleryCategoryDto MapToDto(GalleryCategory category, int imageCount) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Description = category.Description,
        CoverImageUrl = category.CoverImageUrl,
        IsPublished = category.IsPublished,
        DisplayOrder = category.DisplayOrder,
        ImageCount = imageCount,
        CreatedAt = category.CreatedAt
    };
}
