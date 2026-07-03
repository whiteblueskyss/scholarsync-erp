using FluentValidation;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.ExamSchedules;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class ExamScheduleService : IExamScheduleService
{
    private readonly IGenericRepository<ExamSchedule> _repository;
    private readonly IGenericRepository<Exam> _examRepository;
    private readonly IGenericRepository<ClassSection> _classSectionRepository;
    private readonly IGenericRepository<Subject> _subjectRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateExamScheduleDto> _createValidator;
    private readonly IValidator<UpdateExamScheduleDto> _updateValidator;
    private readonly ILogger<ExamScheduleService> _logger;

    public ExamScheduleService(
        IGenericRepository<ExamSchedule> repository,
        IGenericRepository<Exam> examRepository,
        IGenericRepository<ClassSection> classSectionRepository,
        IGenericRepository<Subject> subjectRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateExamScheduleDto> createValidator,
        IValidator<UpdateExamScheduleDto> updateValidator,
        ILogger<ExamScheduleService> logger)
    {
        _repository = repository;
        _examRepository = examRepository;
        _classSectionRepository = classSectionRepository;
        _subjectRepository = subjectRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<ExamScheduleDto>>> GetByExamAsync(long examId, CancellationToken ct = default)
    {
        var examExists = await _examRepository.ExistsAsync(examId, ct);
        if (!examExists)
            return Result<IEnumerable<ExamScheduleDto>>.Failure($"Exam with ID '{examId}' was not found.", ErrorCodes.NotFound);

        var schedules = await _repository.FindAsync(x => x.ExamId == examId, ct);
        var dtos = await MapToDtosAsync(schedules, ct);
        return Result<IEnumerable<ExamScheduleDto>>.Success(dtos);
    }

    public async Task<Result<IEnumerable<ExamScheduleDto>>> GetBySectionAsync(long sectionId, long examId, CancellationToken ct = default)
    {
        var schedules = await _repository.FindAsync(
            x => x.ClassSectionId == sectionId && x.ExamId == examId, ct);
        var dtos = await MapToDtosAsync(schedules, ct);
        return Result<IEnumerable<ExamScheduleDto>>.Success(dtos);
    }

    public async Task<Result<ExamScheduleDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var schedule = await _repository.GetByIdAsync(id, ct);
        if (schedule is null)
            return Result<ExamScheduleDto>.Failure($"Exam schedule with ID '{id}' was not found.", ErrorCodes.NotFound);

        return Result<ExamScheduleDto>.Success(await MapToDtoAsync(schedule, ct));
    }

    public async Task<Result<ExamScheduleDto>> CreateAsync(CreateExamScheduleDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<ExamScheduleDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var exam = await _examRepository.GetByIdAsync(dto.ExamId, ct);
        if (exam is null)
            return Result<ExamScheduleDto>.Failure($"Exam with ID '{dto.ExamId}' was not found.", ErrorCodes.NotFound);

        var sectionExists = await _classSectionRepository.ExistsAsync(dto.ClassSectionId, ct);
        if (!sectionExists)
            return Result<ExamScheduleDto>.Failure($"Class section with ID '{dto.ClassSectionId}' was not found.", ErrorCodes.NotFound);

        var subjectExists = await _subjectRepository.ExistsAsync(dto.SubjectId, ct);
        if (!subjectExists)
            return Result<ExamScheduleDto>.Failure($"Subject with ID '{dto.SubjectId}' was not found.", ErrorCodes.NotFound);

        var duplicate = await _repository.AnyAsync(
            x => x.ExamId == dto.ExamId && x.ClassSectionId == dto.ClassSectionId && x.SubjectId == dto.SubjectId, ct);
        if (duplicate)
            return Result<ExamScheduleDto>.Failure(
                "A schedule for this exam, section, and subject combination already exists.", ErrorCodes.Conflict);

        var schedule = new ExamSchedule
        {
            ExamId = dto.ExamId,
            ClassSectionId = dto.ClassSectionId,
            SubjectId = dto.SubjectId,
            ExamDate = dto.ExamDate,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            TotalMarks = dto.TotalMarks,
            PassMarks = dto.PassMarks,
            Venue = dto.Venue
        };

        await _repository.AddAsync(schedule, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Exam schedule created: ExamId={ExamId}, SectionId={SectionId}, SubjectId={SubjectId} by user {UserId}",
            dto.ExamId, dto.ClassSectionId, dto.SubjectId, _currentUser.UserId);

        return Result<ExamScheduleDto>.Success(await MapToDtoAsync(schedule, ct));
    }

    public async Task<Result<ExamScheduleDto>> UpdateAsync(long id, UpdateExamScheduleDto dto, CancellationToken ct = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<ExamScheduleDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var schedule = await _repository.GetByIdAsync(id, ct);
        if (schedule is null)
            return Result<ExamScheduleDto>.Failure($"Exam schedule with ID '{id}' was not found.", ErrorCodes.NotFound);

        schedule.ExamDate = dto.ExamDate;
        schedule.StartTime = dto.StartTime;
        schedule.EndTime = dto.EndTime;
        schedule.TotalMarks = dto.TotalMarks;
        schedule.PassMarks = dto.PassMarks;
        schedule.Venue = dto.Venue;

        _repository.Update(schedule);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Exam schedule updated: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result<ExamScheduleDto>.Success(await MapToDtoAsync(schedule, ct));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var schedule = await _repository.GetByIdAsync(id, ct);
        if (schedule is null)
            return Result.Failure($"Exam schedule with ID '{id}' was not found.", ErrorCodes.NotFound);

        _repository.SoftDelete(schedule);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Exam schedule soft-deleted: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result.Success();
    }

    private async Task<ExamScheduleDto> MapToDtoAsync(ExamSchedule schedule, CancellationToken ct)
    {
        var exam = await _examRepository.GetByIdAsync(schedule.ExamId, ct);
        var section = await _classSectionRepository.GetByIdAsync(schedule.ClassSectionId, ct);
        var subject = await _subjectRepository.GetByIdAsync(schedule.SubjectId, ct);

        return new ExamScheduleDto
        {
            Id = schedule.Id,
            ExamId = schedule.ExamId,
            ExamName = exam?.Name ?? string.Empty,
            ClassSectionId = schedule.ClassSectionId,
            SectionName = section is not null ? section.SectionName.ToString() : string.Empty,
            SubjectId = schedule.SubjectId,
            SubjectName = subject?.Name ?? string.Empty,
            ExamDate = schedule.ExamDate,
            StartTime = schedule.StartTime,
            EndTime = schedule.EndTime,
            TotalMarks = schedule.TotalMarks,
            PassMarks = schedule.PassMarks,
            Venue = schedule.Venue
        };
    }

    private async Task<IEnumerable<ExamScheduleDto>> MapToDtosAsync(IEnumerable<ExamSchedule> schedules, CancellationToken ct)
    {
        var result = new List<ExamScheduleDto>();
        foreach (var schedule in schedules)
            result.Add(await MapToDtoAsync(schedule, ct));
        return result;
    }
}
