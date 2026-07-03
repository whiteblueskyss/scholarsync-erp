using FluentValidation;
using Mapster;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.ExamTypes;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class ExamTypeService : IExamTypeService
{
    private readonly IGenericRepository<ExamType> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateExamTypeDto> _createValidator;
    private readonly IValidator<UpdateExamTypeDto> _updateValidator;
    private readonly ILogger<ExamTypeService> _logger;

    public ExamTypeService(
        IGenericRepository<ExamType> repository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateExamTypeDto> createValidator,
        IValidator<UpdateExamTypeDto> updateValidator,
        ILogger<ExamTypeService> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<ExamTypeDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var examTypes = await _repository.GetAllAsync(ct);
        return Result<IEnumerable<ExamTypeDto>>.Success(examTypes.Adapt<IEnumerable<ExamTypeDto>>());
    }

    public async Task<Result<ExamTypeDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var examType = await _repository.GetByIdAsync(id, ct);
        if (examType is null)
            return Result<ExamTypeDto>.Failure($"Exam type with ID '{id}' was not found.", ErrorCodes.NotFound);

        return Result<ExamTypeDto>.Success(examType.Adapt<ExamTypeDto>());
    }

    public async Task<Result<ExamTypeDto>> CreateAsync(CreateExamTypeDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<ExamTypeDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var nameExists = await _repository.AnyAsync(x => x.Name == dto.Name, ct);
        if (nameExists)
            return Result<ExamTypeDto>.Failure($"An exam type with the name '{dto.Name}' already exists.", ErrorCodes.Conflict);

        var examType = dto.Adapt<ExamType>();

        await _repository.AddAsync(examType, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Exam type created: {Name} by user {UserId}", dto.Name, _currentUser.UserId);

        return Result<ExamTypeDto>.Success(examType.Adapt<ExamTypeDto>());
    }

    public async Task<Result<ExamTypeDto>> UpdateAsync(long id, UpdateExamTypeDto dto, CancellationToken ct = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<ExamTypeDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var examType = await _repository.GetByIdAsync(id, ct);
        if (examType is null)
            return Result<ExamTypeDto>.Failure($"Exam type with ID '{id}' was not found.", ErrorCodes.NotFound);

        if (!string.Equals(examType.Name, dto.Name, StringComparison.OrdinalIgnoreCase))
        {
            var nameExists = await _repository.AnyAsync(x => x.Name == dto.Name, ct);
            if (nameExists)
                return Result<ExamTypeDto>.Failure($"An exam type with the name '{dto.Name}' already exists.", ErrorCodes.Conflict);
        }

        examType.Name = dto.Name;
        examType.Description = dto.Description;
        examType.TotalMarksWeightage = dto.TotalMarksWeightage;

        _repository.Update(examType);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Exam type updated: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result<ExamTypeDto>.Success(examType.Adapt<ExamTypeDto>());
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var examType = await _repository.GetByIdAsync(id, ct);
        if (examType is null)
            return Result.Failure($"Exam type with ID '{id}' was not found.", ErrorCodes.NotFound);

        _repository.SoftDelete(examType);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Exam type soft-deleted: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result.Success();
    }
}
