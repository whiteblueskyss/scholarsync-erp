using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.ClassSubjects;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class ClassSubjectService : IClassSubjectService
{
    private readonly IGenericRepository<ClassSubject> _repository;
    private readonly IGenericRepository<SchoolClass> _classRepository;
    private readonly IGenericRepository<Subject> _subjectRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<ClassSubjectService> _logger;

    public ClassSubjectService(
        IGenericRepository<ClassSubject> repository,
        IGenericRepository<SchoolClass> classRepository,
        IGenericRepository<Subject> subjectRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        ILogger<ClassSubjectService> logger)
    {
        _repository = repository;
        _classRepository = classRepository;
        _subjectRepository = subjectRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<ClassSubjectDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var classSubjects = await _repository.FindAsync(_ => true, ct);
        var classes = await _classRepository.GetAllAsync(ct);
        var subjects = await _subjectRepository.GetAllAsync(ct);

        var classMap = classes.ToDictionary(c => c.Id, c => c.Name);
        var subjectMap = subjects.ToDictionary(s => s.Id, s => s.Name);

        return Result<IEnumerable<ClassSubjectDto>>.Success(
            classSubjects.Select(cs => MapToDto(cs, classMap, subjectMap)));
    }

    public async Task<Result<ClassSubjectDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var classSubject = await _repository.GetByIdAsync(id, ct);
        if (classSubject is null)
            return Result<ClassSubjectDto>.Failure($"Class subject with ID '{id}' was not found.", ErrorCodes.NotFound);

        var schoolClass = await _classRepository.GetByIdAsync(classSubject.ClassId, ct);
        var subject = await _subjectRepository.GetByIdAsync(classSubject.SubjectId, ct);

        return Result<ClassSubjectDto>.Success(MapToDto(
            classSubject,
            schoolClass?.Name ?? string.Empty,
            subject?.Name ?? string.Empty));
    }

    public async Task<Result<IEnumerable<ClassSubjectDto>>> GetByClassIdAsync(long classId, CancellationToken ct = default)
    {
        var classExists = await _classRepository.ExistsAsync(classId, ct);
        if (!classExists)
            return Result<IEnumerable<ClassSubjectDto>>.Failure($"School class with ID '{classId}' was not found.", ErrorCodes.NotFound);

        var classSubjects = await _repository.FindAsync(cs => cs.ClassId == classId, ct);
        var subjects = await _subjectRepository.GetAllAsync(ct);
        var subjectMap = subjects.ToDictionary(s => s.Id, s => s.Name);
        var schoolClass = await _classRepository.GetByIdAsync(classId, ct);
        var className = schoolClass?.Name ?? string.Empty;

        return Result<IEnumerable<ClassSubjectDto>>.Success(
            classSubjects.Select(cs => MapToDto(
                cs,
                className,
                subjectMap.TryGetValue(cs.SubjectId, out var name) ? name : string.Empty)));
    }

    public async Task<Result<ClassSubjectDto>> CreateAsync(CreateClassSubjectDto dto, CancellationToken ct = default)
    {
        if (dto.WeeklyPeriods <= 0)
            return Result<ClassSubjectDto>.Failure("Weekly periods must be greater than zero.", ErrorCodes.ValidationFailed);

        var schoolClass = await _classRepository.GetByIdAsync(dto.ClassId, ct);
        if (schoolClass is null)
            return Result<ClassSubjectDto>.Failure($"School class with ID '{dto.ClassId}' was not found.", ErrorCodes.NotFound);

        var subject = await _subjectRepository.GetByIdAsync(dto.SubjectId, ct);
        if (subject is null)
            return Result<ClassSubjectDto>.Failure($"Subject with ID '{dto.SubjectId}' was not found.", ErrorCodes.NotFound);

        var duplicate = await _repository.AnyAsync(cs => cs.ClassId == dto.ClassId && cs.SubjectId == dto.SubjectId, ct);
        if (duplicate)
            return Result<ClassSubjectDto>.Failure(
                $"Subject '{subject.Name}' is already assigned to this class.", ErrorCodes.Conflict);

        var classSubject = new ClassSubject
        {
            ClassId = dto.ClassId,
            SubjectId = dto.SubjectId,
            WeeklyPeriods = dto.WeeklyPeriods
        };

        await _repository.AddAsync(classSubject, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Class subject created: ClassId={ClassId} SubjectId={SubjectId} by user {UserId}",
            dto.ClassId, dto.SubjectId, _currentUser.UserId);

        return Result<ClassSubjectDto>.Success(MapToDto(classSubject, schoolClass.Name, subject.Name));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var classSubject = await _repository.GetByIdAsync(id, ct);
        if (classSubject is null)
            return Result.Failure($"Class subject with ID '{id}' was not found.", ErrorCodes.NotFound);

        _repository.SoftDelete(classSubject);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Class subject soft-deleted: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result.Success();
    }

    private static ClassSubjectDto MapToDto(ClassSubject cs, string className, string subjectName) => new()
    {
        Id = cs.Id,
        ClassId = cs.ClassId,
        ClassName = className,
        SubjectId = cs.SubjectId,
        SubjectName = subjectName,
        WeeklyPeriods = cs.WeeklyPeriods
    };

    private static ClassSubjectDto MapToDto(
        ClassSubject cs,
        Dictionary<long, string> classMap,
        Dictionary<long, string> subjectMap) =>
        MapToDto(
            cs,
            classMap.TryGetValue(cs.ClassId, out var cn) ? cn : string.Empty,
            subjectMap.TryGetValue(cs.SubjectId, out var sn) ? sn : string.Empty);
}
