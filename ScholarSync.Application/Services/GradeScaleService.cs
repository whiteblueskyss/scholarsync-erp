using FluentValidation;
using Mapster;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.GradeScales;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class GradeScaleService : IGradeScaleService
{
    private readonly IGenericRepository<GradeScale> _repository;
    private readonly IGenericRepository<AcademicYear> _academicYearRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateGradeScaleDto> _createValidator;
    private readonly IValidator<UpdateGradeScaleDto> _updateValidator;
    private readonly ILogger<GradeScaleService> _logger;

    public GradeScaleService(
        IGenericRepository<GradeScale> repository,
        IGenericRepository<AcademicYear> academicYearRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateGradeScaleDto> createValidator,
        IValidator<UpdateGradeScaleDto> updateValidator,
        ILogger<GradeScaleService> logger)
    {
        _repository = repository;
        _academicYearRepository = academicYearRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<GradeScaleDto>>> GetAllAsync(long? academicYearId = null, CancellationToken ct = default)
    {
        IEnumerable<GradeScale> gradeScales;

        if (academicYearId.HasValue)
            gradeScales = await _repository.FindAsync(x => x.AcademicYearId == academicYearId.Value, ct);
        else
            gradeScales = await _repository.GetAllAsync(ct);

        return Result<IEnumerable<GradeScaleDto>>.Success(gradeScales.Adapt<IEnumerable<GradeScaleDto>>());
    }

    public async Task<Result<GradeScaleDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var gradeScale = await _repository.GetByIdAsync(id, ct);
        if (gradeScale is null)
            return Result<GradeScaleDto>.Failure($"Grade scale with ID '{id}' was not found.", ErrorCodes.NotFound);

        return Result<GradeScaleDto>.Success(gradeScale.Adapt<GradeScaleDto>());
    }

    public async Task<Result<GradeScaleDto>> CreateAsync(CreateGradeScaleDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<GradeScaleDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        if (dto.AcademicYearId.HasValue)
        {
            var yearExists = await _academicYearRepository.ExistsAsync(dto.AcademicYearId.Value, ct);
            if (!yearExists)
                return Result<GradeScaleDto>.Failure(
                    $"Academic year with ID '{dto.AcademicYearId}' was not found.", ErrorCodes.NotFound);
        }

        var duplicate = await _repository.AnyAsync(
            x => x.AcademicYearId == dto.AcademicYearId && x.GradeLetter == dto.GradeLetter, ct);
        if (duplicate)
            return Result<GradeScaleDto>.Failure(
                $"A grade scale with letter '{dto.GradeLetter}' already exists for this academic year.", ErrorCodes.Conflict);

        var gradeScale = dto.Adapt<GradeScale>();

        await _repository.AddAsync(gradeScale, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Grade scale created: {GradeLetter} (AcademicYearId: {YearId}) by user {UserId}",
            dto.GradeLetter, dto.AcademicYearId, _currentUser.UserId);

        return Result<GradeScaleDto>.Success(gradeScale.Adapt<GradeScaleDto>());
    }

    public async Task<Result<GradeScaleDto>> UpdateAsync(long id, UpdateGradeScaleDto dto, CancellationToken ct = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<GradeScaleDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var gradeScale = await _repository.GetByIdAsync(id, ct);
        if (gradeScale is null)
            return Result<GradeScaleDto>.Failure($"Grade scale with ID '{id}' was not found.", ErrorCodes.NotFound);

        if (dto.AcademicYearId.HasValue)
        {
            var yearExists = await _academicYearRepository.ExistsAsync(dto.AcademicYearId.Value, ct);
            if (!yearExists)
                return Result<GradeScaleDto>.Failure(
                    $"Academic year with ID '{dto.AcademicYearId}' was not found.", ErrorCodes.NotFound);
        }

        var letterChanged = !string.Equals(gradeScale.GradeLetter, dto.GradeLetter, StringComparison.OrdinalIgnoreCase);
        var yearChanged = gradeScale.AcademicYearId != dto.AcademicYearId;

        if (letterChanged || yearChanged)
        {
            var duplicate = await _repository.AnyAsync(
                x => x.Id != id && x.AcademicYearId == dto.AcademicYearId && x.GradeLetter == dto.GradeLetter, ct);
            if (duplicate)
                return Result<GradeScaleDto>.Failure(
                    $"A grade scale with letter '{dto.GradeLetter}' already exists for this academic year.", ErrorCodes.Conflict);
        }

        gradeScale.AcademicYearId = dto.AcademicYearId;
        gradeScale.GradeLetter = dto.GradeLetter;
        gradeScale.MinPercentage = dto.MinPercentage;
        gradeScale.MaxPercentage = dto.MaxPercentage;
        gradeScale.GradePoint = dto.GradePoint;
        gradeScale.Description = dto.Description;

        _repository.Update(gradeScale);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Grade scale updated: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result<GradeScaleDto>.Success(gradeScale.Adapt<GradeScaleDto>());
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var gradeScale = await _repository.GetByIdAsync(id, ct);
        if (gradeScale is null)
            return Result.Failure($"Grade scale with ID '{id}' was not found.", ErrorCodes.NotFound);

        _repository.SoftDelete(gradeScale);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Grade scale soft-deleted: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result.Success();
    }
}
