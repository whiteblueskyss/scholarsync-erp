using FluentValidation;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.Exams;
using ScholarSync.Domain.Entities;
using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.Services;

public class ExamService : IExamService
{
    private readonly IGenericRepository<Exam> _repository;
    private readonly IGenericRepository<ExamType> _examTypeRepository;
    private readonly IGenericRepository<AcademicYear> _academicYearRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateExamDto> _createValidator;
    private readonly IValidator<UpdateExamDto> _updateValidator;
    private readonly ILogger<ExamService> _logger;

    public ExamService(
        IGenericRepository<Exam> repository,
        IGenericRepository<ExamType> examTypeRepository,
        IGenericRepository<AcademicYear> academicYearRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateExamDto> createValidator,
        IValidator<UpdateExamDto> updateValidator,
        ILogger<ExamService> logger)
    {
        _repository = repository;
        _examTypeRepository = examTypeRepository;
        _academicYearRepository = academicYearRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<ExamDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var exams = await _repository.FindAsync(_ => true, ct);
        var dtos = await MapToDtosAsync(exams, ct);
        return Result<IEnumerable<ExamDto>>.Success(dtos);
    }

    public async Task<Result<ExamDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var exam = await _repository.GetByIdAsync(id, ct);
        if (exam is null)
            return Result<ExamDto>.Failure($"Exam with ID '{id}' was not found.", ErrorCodes.NotFound);

        var dto = await MapToDtoAsync(exam, ct);
        return Result<ExamDto>.Success(dto);
    }

    public async Task<Result<IEnumerable<ExamDto>>> GetByAcademicYearAsync(long yearId, CancellationToken ct = default)
    {
        var yearExists = await _academicYearRepository.ExistsAsync(yearId, ct);
        if (!yearExists)
            return Result<IEnumerable<ExamDto>>.Failure($"Academic year with ID '{yearId}' was not found.", ErrorCodes.NotFound);

        var exams = await _repository.FindAsync(x => x.AcademicYearId == yearId, ct);
        var dtos = await MapToDtosAsync(exams, ct);
        return Result<IEnumerable<ExamDto>>.Success(dtos);
    }

    public async Task<Result<ExamDto>> CreateAsync(CreateExamDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<ExamDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var examType = await _examTypeRepository.GetByIdAsync(dto.ExamTypeId, ct);
        if (examType is null)
            return Result<ExamDto>.Failure($"Exam type with ID '{dto.ExamTypeId}' was not found.", ErrorCodes.NotFound);

        var academicYear = await _academicYearRepository.GetByIdAsync(dto.AcademicYearId, ct);
        if (academicYear is null)
            return Result<ExamDto>.Failure($"Academic year with ID '{dto.AcademicYearId}' was not found.", ErrorCodes.NotFound);

        var nameConflict = await _repository.AnyAsync(
            x => x.AcademicYearId == dto.AcademicYearId && x.Name == dto.Name, ct);
        if (nameConflict)
            return Result<ExamDto>.Failure(
                $"An exam with the name '{dto.Name}' already exists in this academic year.", ErrorCodes.Conflict);

        var exam = new Exam
        {
            ExamTypeId = dto.ExamTypeId,
            AcademicYearId = dto.AcademicYearId,
            Name = dto.Name,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Status = ExamStatus.Scheduled,
            IsResultPublished = false
        };

        await _repository.AddAsync(exam, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Exam created: {Name} (AcademicYear: {YearId}) by user {UserId}",
            dto.Name, dto.AcademicYearId, _currentUser.UserId);

        var created = await _repository.GetByIdAsync(exam.Id, ct);
        return Result<ExamDto>.Success(await MapToDtoAsync(created!, ct));
    }

    public async Task<Result<ExamDto>> UpdateAsync(long id, UpdateExamDto dto, CancellationToken ct = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<ExamDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var exam = await _repository.GetByIdAsync(id, ct);
        if (exam is null)
            return Result<ExamDto>.Failure($"Exam with ID '{id}' was not found.", ErrorCodes.NotFound);

        if (!string.Equals(exam.Name, dto.Name, StringComparison.OrdinalIgnoreCase))
        {
            var nameConflict = await _repository.AnyAsync(
                x => x.AcademicYearId == exam.AcademicYearId && x.Name == dto.Name, ct);
            if (nameConflict)
                return Result<ExamDto>.Failure(
                    $"An exam with the name '{dto.Name}' already exists in this academic year.", ErrorCodes.Conflict);
        }

        exam.Name = dto.Name;
        exam.StartDate = dto.StartDate;
        exam.EndDate = dto.EndDate;

        _repository.Update(exam);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Exam updated: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result<ExamDto>.Success(await MapToDtoAsync(exam, ct));
    }

    public async Task<Result<ExamDto>> UpdateStatusAsync(long id, ExamStatus status, CancellationToken ct = default)
    {
        var exam = await _repository.GetByIdAsync(id, ct);
        if (exam is null)
            return Result<ExamDto>.Failure($"Exam with ID '{id}' was not found.", ErrorCodes.NotFound);

        exam.Status = status;

        _repository.Update(exam);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Exam status updated: {Id} -> {Status} by user {UserId}", id, status, _currentUser.UserId);

        return Result<ExamDto>.Success(await MapToDtoAsync(exam, ct));
    }

    public async Task<Result<ExamDto>> PublishResultsAsync(long id, CancellationToken ct = default)
    {
        var exam = await _repository.GetByIdAsync(id, ct);
        if (exam is null)
            return Result<ExamDto>.Failure($"Exam with ID '{id}' was not found.", ErrorCodes.NotFound);

        if (exam.Status != ExamStatus.Completed)
            return Result<ExamDto>.Failure("Results can only be published for completed exams.", ErrorCodes.ValidationFailed);

        if (exam.IsResultPublished)
            return Result<ExamDto>.Failure("Results for this exam have already been published.", ErrorCodes.Conflict);

        exam.IsResultPublished = true;

        _repository.Update(exam);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Exam results published: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result<ExamDto>.Success(await MapToDtoAsync(exam, ct));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var exam = await _repository.GetByIdAsync(id, ct);
        if (exam is null)
            return Result.Failure($"Exam with ID '{id}' was not found.", ErrorCodes.NotFound);

        _repository.SoftDelete(exam);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Exam soft-deleted: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result.Success();
    }

    private async Task<ExamDto> MapToDtoAsync(Exam exam, CancellationToken ct)
    {
        var examType = await _examTypeRepository.GetByIdAsync(exam.ExamTypeId, ct);
        var academicYear = await _academicYearRepository.GetByIdAsync(exam.AcademicYearId, ct);

        return new ExamDto
        {
            Id = exam.Id,
            ExamTypeName = examType?.Name ?? string.Empty,
            AcademicYearName = academicYear?.Name ?? string.Empty,
            Name = exam.Name,
            StartDate = exam.StartDate,
            EndDate = exam.EndDate,
            Status = exam.Status,
            IsResultPublished = exam.IsResultPublished
        };
    }

    private async Task<IEnumerable<ExamDto>> MapToDtosAsync(IEnumerable<Exam> exams, CancellationToken ct)
    {
        var result = new List<ExamDto>();
        foreach (var exam in exams)
            result.Add(await MapToDtoAsync(exam, ct));
        return result;
    }
}
