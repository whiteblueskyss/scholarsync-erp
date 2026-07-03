using FluentValidation;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.StudentResults;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class StudentResultService : IStudentResultService
{
    private readonly IGenericRepository<StudentResult> _repository;
    private readonly IGenericRepository<StudentEnrollment> _enrollmentRepository;
    private readonly IGenericRepository<ExamSchedule> _scheduleRepository;
    private readonly IGenericRepository<Student> _studentRepository;
    private readonly IGenericRepository<Subject> _subjectRepository;
    private readonly IGenericRepository<Exam> _examRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateStudentResultDto> _createValidator;
    private readonly IValidator<UpdateStudentResultDto> _updateValidator;
    private readonly ILogger<StudentResultService> _logger;

    public StudentResultService(
        IGenericRepository<StudentResult> repository,
        IGenericRepository<StudentEnrollment> enrollmentRepository,
        IGenericRepository<ExamSchedule> scheduleRepository,
        IGenericRepository<Student> studentRepository,
        IGenericRepository<Subject> subjectRepository,
        IGenericRepository<Exam> examRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateStudentResultDto> createValidator,
        IValidator<UpdateStudentResultDto> updateValidator,
        ILogger<StudentResultService> logger)
    {
        _repository = repository;
        _enrollmentRepository = enrollmentRepository;
        _scheduleRepository = scheduleRepository;
        _studentRepository = studentRepository;
        _subjectRepository = subjectRepository;
        _examRepository = examRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<StudentResultDto>>> GetByEnrollmentAsync(long enrollmentId, CancellationToken ct = default)
    {
        var enrollmentExists = await _enrollmentRepository.ExistsAsync(enrollmentId, ct);
        if (!enrollmentExists)
            return Result<IEnumerable<StudentResultDto>>.Failure(
                $"Student enrollment with ID '{enrollmentId}' was not found.", ErrorCodes.NotFound);

        var results = await _repository.FindAsync(x => x.StudentEnrollmentId == enrollmentId, ct);
        var dtos = await MapToDtosAsync(results, ct);
        return Result<IEnumerable<StudentResultDto>>.Success(dtos);
    }

    public async Task<Result<IEnumerable<StudentResultDto>>> GetByScheduleAsync(long scheduleId, CancellationToken ct = default)
    {
        var scheduleExists = await _scheduleRepository.ExistsAsync(scheduleId, ct);
        if (!scheduleExists)
            return Result<IEnumerable<StudentResultDto>>.Failure(
                $"Exam schedule with ID '{scheduleId}' was not found.", ErrorCodes.NotFound);

        var results = await _repository.FindAsync(x => x.ExamScheduleId == scheduleId, ct);
        var dtos = await MapToDtosAsync(results, ct);
        return Result<IEnumerable<StudentResultDto>>.Success(dtos);
    }

    public async Task<Result<StudentResultDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var result = await _repository.GetByIdAsync(id, ct);
        if (result is null)
            return Result<StudentResultDto>.Failure($"Student result with ID '{id}' was not found.", ErrorCodes.NotFound);

        return Result<StudentResultDto>.Success(await MapToDtoAsync(result, ct));
    }

    public async Task<Result<StudentResultDto>> CreateAsync(CreateStudentResultDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<StudentResultDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var enrollment = await _enrollmentRepository.GetByIdAsync(dto.StudentEnrollmentId, ct);
        if (enrollment is null)
            return Result<StudentResultDto>.Failure(
                $"Student enrollment with ID '{dto.StudentEnrollmentId}' was not found.", ErrorCodes.NotFound);

        var schedule = await _scheduleRepository.GetByIdAsync(dto.ExamScheduleId, ct);
        if (schedule is null)
            return Result<StudentResultDto>.Failure(
                $"Exam schedule with ID '{dto.ExamScheduleId}' was not found.", ErrorCodes.NotFound);

        if (dto.MarksObtained.HasValue && dto.MarksObtained > schedule.TotalMarks)
            return Result<StudentResultDto>.Failure(
                $"Marks obtained ({dto.MarksObtained}) cannot exceed total marks ({schedule.TotalMarks}).",
                ErrorCodes.ValidationFailed);

        var duplicate = await _repository.AnyAsync(
            x => x.StudentEnrollmentId == dto.StudentEnrollmentId && x.ExamScheduleId == dto.ExamScheduleId, ct);
        if (duplicate)
            return Result<StudentResultDto>.Failure(
                "A result for this student and exam schedule combination already exists.", ErrorCodes.Conflict);

        var result = new StudentResult
        {
            StudentEnrollmentId = dto.StudentEnrollmentId,
            ExamScheduleId = dto.ExamScheduleId,
            MarksObtained = dto.IsAbsent ? null : dto.MarksObtained,
            IsAbsent = dto.IsAbsent,
            Remarks = dto.Remarks,
            IsPublished = false
        };

        await _repository.AddAsync(result, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Student result created: EnrollmentId={EnrollmentId}, ScheduleId={ScheduleId} by user {UserId}",
            dto.StudentEnrollmentId, dto.ExamScheduleId, _currentUser.UserId);

        return Result<StudentResultDto>.Success(await MapToDtoAsync(result, ct));
    }

    public async Task<Result<StudentResultDto>> UpdateAsync(long id, UpdateStudentResultDto dto, CancellationToken ct = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<StudentResultDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var result = await _repository.GetByIdAsync(id, ct);
        if (result is null)
            return Result<StudentResultDto>.Failure($"Student result with ID '{id}' was not found.", ErrorCodes.NotFound);

        if (!dto.IsAbsent && dto.MarksObtained.HasValue)
        {
            var schedule = await _scheduleRepository.GetByIdAsync(result.ExamScheduleId, ct);
            if (schedule is not null && dto.MarksObtained > schedule.TotalMarks)
                return Result<StudentResultDto>.Failure(
                    $"Marks obtained ({dto.MarksObtained}) cannot exceed total marks ({schedule.TotalMarks}).",
                    ErrorCodes.ValidationFailed);
        }

        result.MarksObtained = dto.IsAbsent ? null : dto.MarksObtained;
        result.Grade = dto.Grade;
        result.GradePoint = dto.GradePoint;
        result.IsAbsent = dto.IsAbsent;
        result.Remarks = dto.Remarks;

        _repository.Update(result);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Student result updated: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result<StudentResultDto>.Success(await MapToDtoAsync(result, ct));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var result = await _repository.GetByIdAsync(id, ct);
        if (result is null)
            return Result.Failure($"Student result with ID '{id}' was not found.", ErrorCodes.NotFound);

        _repository.SoftDelete(result);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Student result soft-deleted: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result.Success();
    }

    private async Task<StudentResultDto> MapToDtoAsync(StudentResult result, CancellationToken ct)
    {
        var enrollment = await _enrollmentRepository.GetByIdAsync(result.StudentEnrollmentId, ct);
        var student = enrollment is not null
            ? await _studentRepository.GetByIdAsync(enrollment.StudentId, ct)
            : null;

        var schedule = await _scheduleRepository.GetByIdAsync(result.ExamScheduleId, ct);
        var subject = schedule is not null
            ? await _subjectRepository.GetByIdAsync(schedule.SubjectId, ct)
            : null;
        var exam = schedule is not null
            ? await _examRepository.GetByIdAsync(schedule.ExamId, ct)
            : null;

        return new StudentResultDto
        {
            Id = result.Id,
            StudentName = student?.FullName ?? string.Empty,
            SubjectName = subject?.Name ?? string.Empty,
            ExamName = exam?.Name ?? string.Empty,
            MarksObtained = result.MarksObtained,
            Grade = result.Grade,
            GradePoint = result.GradePoint,
            IsAbsent = result.IsAbsent,
            IsPublished = result.IsPublished,
            Remarks = result.Remarks
        };
    }

    private async Task<IEnumerable<StudentResultDto>> MapToDtosAsync(IEnumerable<StudentResult> results, CancellationToken ct)
    {
        var dtos = new List<StudentResultDto>();
        foreach (var result in results)
            dtos.Add(await MapToDtoAsync(result, ct));
        return dtos;
    }
}
