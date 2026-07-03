using FluentValidation;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.Admissions;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class AdmissionDocumentService : IAdmissionDocumentService
{
    private readonly IGenericRepository<AdmissionDocument> _repository;
    private readonly IGenericRepository<AdmissionApplication> _applicationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateAdmissionDocumentDto> _createValidator;
    private readonly ILogger<AdmissionDocumentService> _logger;

    public AdmissionDocumentService(
        IGenericRepository<AdmissionDocument> repository,
        IGenericRepository<AdmissionApplication> applicationRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateAdmissionDocumentDto> createValidator,
        ILogger<AdmissionDocumentService> logger)
    {
        _repository = repository;
        _applicationRepository = applicationRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<AdmissionDocumentDto>>> GetByApplicationAsync(
        long applicationId, CancellationToken ct = default)
    {
        var applicationExists = await _applicationRepository.ExistsAsync(applicationId, ct);
        if (!applicationExists)
            return Result<IEnumerable<AdmissionDocumentDto>>.Failure(
                $"Admission application with ID '{applicationId}' was not found.", ErrorCodes.NotFound);

        var docs = await _repository.FindAsync(d => d.AdmissionApplicationId == applicationId, ct);
        var dtos = docs
            .OrderBy(d => d.UploadedAt)
            .Select(MapToDto);

        return Result<IEnumerable<AdmissionDocumentDto>>.Success(dtos);
    }

    public async Task<Result<AdmissionDocumentDto>> CreateAsync(
        CreateAdmissionDocumentDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<AdmissionDocumentDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var applicationExists = await _applicationRepository.ExistsAsync(dto.AdmissionApplicationId, ct);
        if (!applicationExists)
            return Result<AdmissionDocumentDto>.Failure(
                $"Admission application with ID '{dto.AdmissionApplicationId}' was not found.", ErrorCodes.NotFound);

        var duplicate = await _repository.AnyAsync(
            d => d.AdmissionApplicationId == dto.AdmissionApplicationId &&
                 d.DocumentName == dto.DocumentName.Trim(), ct);
        if (duplicate)
            return Result<AdmissionDocumentDto>.Failure(
                $"A document named '{dto.DocumentName}' already exists for this application.", ErrorCodes.Conflict);

        var document = new AdmissionDocument
        {
            AdmissionApplicationId = dto.AdmissionApplicationId,
            DocumentName = dto.DocumentName.Trim(),
            DocumentUrl = dto.DocumentUrl.Trim(),
            UploadedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(document, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Admission document added: '{DocumentName}' for application {ApplicationId} by user {UserId}",
            document.DocumentName, dto.AdmissionApplicationId, _currentUser.UserId);

        return Result<AdmissionDocumentDto>.Success(MapToDto(document));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var document = await _repository.GetByIdAsync(id, ct);
        if (document is null)
            return Result.Failure($"Admission document with ID '{id}' was not found.", ErrorCodes.NotFound);

        _repository.SoftDelete(document);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Admission document soft-deleted: ID {DocumentId} by user {UserId}",
            id, _currentUser.UserId);

        return Result.Success();
    }

    private static AdmissionDocumentDto MapToDto(AdmissionDocument doc) => new()
    {
        Id = doc.Id,
        AdmissionApplicationId = doc.AdmissionApplicationId,
        DocumentName = doc.DocumentName,
        DocumentUrl = doc.DocumentUrl,
        UploadedAt = doc.UploadedAt
    };
}
