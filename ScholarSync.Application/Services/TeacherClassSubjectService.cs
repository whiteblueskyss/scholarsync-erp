using FluentValidation;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.TeacherClassSubjects;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class TeacherClassSubjectService : ITeacherClassSubjectService
{
    private readonly IGenericRepository<TeacherClassSubject> _tcsRepository;
    private readonly IGenericRepository<Teacher> _teacherRepository;
    private readonly IGenericRepository<ClassSection> _sectionRepository;
    private readonly IGenericRepository<Subject> _subjectRepository;
    private readonly IGenericRepository<AcademicYear> _academicYearRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateTeacherClassSubjectDto> _createValidator;
    private readonly ILogger<TeacherClassSubjectService> _logger;

    public TeacherClassSubjectService(
        IGenericRepository<TeacherClassSubject> tcsRepository,
        IGenericRepository<Teacher> teacherRepository,
        IGenericRepository<ClassSection> sectionRepository,
        IGenericRepository<Subject> subjectRepository,
        IGenericRepository<AcademicYear> academicYearRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateTeacherClassSubjectDto> createValidator,
        ILogger<TeacherClassSubjectService> logger)
    {
        _tcsRepository = tcsRepository;
        _teacherRepository = teacherRepository;
        _sectionRepository = sectionRepository;
        _subjectRepository = subjectRepository;
        _academicYearRepository = academicYearRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<TeacherClassSubjectDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _tcsRepository.GetAllAsync(ct);
        var dtos = await MapToDtosAsync(items, ct);
        return Result<IEnumerable<TeacherClassSubjectDto>>.Success(dtos);
    }

    public async Task<Result<TeacherClassSubjectDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var item = await _tcsRepository.GetByIdAsync(id, ct);
        if (item is null)
            return Result<TeacherClassSubjectDto>.Failure(
                $"Teacher class subject assignment with ID '{id}' was not found.", ErrorCodes.NotFound);

        return Result<TeacherClassSubjectDto>.Success(await MapToDtoAsync(item, ct));
    }

    public async Task<Result<IEnumerable<TeacherClassSubjectDto>>> GetByTeacherAsync(long teacherId, CancellationToken ct = default)
    {
        var items = await _tcsRepository.FindAsync(t => t.TeacherId == teacherId, ct);
        var dtos = await MapToDtosAsync(items, ct);
        return Result<IEnumerable<TeacherClassSubjectDto>>.Success(dtos);
    }

    public async Task<Result<IEnumerable<TeacherClassSubjectDto>>> GetBySectionAsync(long sectionId, long yearId, CancellationToken ct = default)
    {
        var items = await _tcsRepository.FindAsync(
            t => t.ClassSectionId == sectionId && t.AcademicYearId == yearId, ct);
        var dtos = await MapToDtosAsync(items, ct);
        return Result<IEnumerable<TeacherClassSubjectDto>>.Success(dtos);
    }

    public async Task<Result<TeacherClassSubjectDto>> CreateAsync(CreateTeacherClassSubjectDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<TeacherClassSubjectDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var teacherExists = await _teacherRepository.ExistsAsync(dto.TeacherId, ct);
        if (!teacherExists)
            return Result<TeacherClassSubjectDto>.Failure(
                $"Teacher with ID '{dto.TeacherId}' was not found.", ErrorCodes.NotFound);

        var sectionExists = await _sectionRepository.ExistsAsync(dto.ClassSectionId, ct);
        if (!sectionExists)
            return Result<TeacherClassSubjectDto>.Failure(
                $"Class section with ID '{dto.ClassSectionId}' was not found.", ErrorCodes.NotFound);

        var subjectExists = await _subjectRepository.ExistsAsync(dto.SubjectId, ct);
        if (!subjectExists)
            return Result<TeacherClassSubjectDto>.Failure(
                $"Subject with ID '{dto.SubjectId}' was not found.", ErrorCodes.NotFound);

        var yearExists = await _academicYearRepository.ExistsAsync(dto.AcademicYearId, ct);
        if (!yearExists)
            return Result<TeacherClassSubjectDto>.Failure(
                $"Academic year with ID '{dto.AcademicYearId}' was not found.", ErrorCodes.NotFound);

        var duplicate = await _tcsRepository.AnyAsync(
            t => t.ClassSectionId == dto.ClassSectionId
              && t.SubjectId == dto.SubjectId
              && t.AcademicYearId == dto.AcademicYearId, ct);
        if (duplicate)
            return Result<TeacherClassSubjectDto>.Failure(
                "This subject is already assigned to a teacher in this section for the selected academic year.",
                ErrorCodes.Conflict);

        var entity = new TeacherClassSubject
        {
            TeacherId = dto.TeacherId,
            ClassSectionId = dto.ClassSectionId,
            SubjectId = dto.SubjectId,
            AcademicYearId = dto.AcademicYearId,
            IsActive = true
        };

        try
        {
            await _tcsRepository.AddAsync(entity, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation(
                "TeacherClassSubject created: Teacher {TeacherId}, Section {SectionId}, Subject {SubjectId}, Year {YearId}",
                dto.TeacherId, dto.ClassSectionId, dto.SubjectId, dto.AcademicYearId);

            var created = await _tcsRepository.GetByIdAsync(entity.Id, ct);
            return Result<TeacherClassSubjectDto>.Success(await MapToDtoAsync(created!, ct));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create TeacherClassSubject for Teacher {TeacherId}", dto.TeacherId);
            return Result<TeacherClassSubjectDto>.Failure(
                "An error occurred while creating the teacher class subject assignment.", ErrorCodes.DatabaseError);
        }
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await _tcsRepository.GetByIdAsync(id, ct);
        if (entity is null)
            return Result.Failure(
                $"Teacher class subject assignment with ID '{id}' was not found.", ErrorCodes.NotFound);

        _tcsRepository.SoftDelete(entity);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("TeacherClassSubject {Id} soft-deleted.", id);
        return Result.Success();
    }

    public async Task<Result<TeacherClassSubjectDto>> ToggleStatusAsync(long id, CancellationToken ct = default)
    {
        var entity = await _tcsRepository.GetByIdAsync(id, ct);
        if (entity is null)
            return Result<TeacherClassSubjectDto>.Failure(
                $"Teacher class subject assignment with ID '{id}' was not found.", ErrorCodes.NotFound);

        entity.IsActive = !entity.IsActive;
        _tcsRepository.Update(entity);
        await _unitOfWork.SaveChangesAsync(ct);

        var status = entity.IsActive ? "activated" : "deactivated";
        _logger.LogInformation("TeacherClassSubject {Id} {Status}.", id, status);

        return Result<TeacherClassSubjectDto>.Success(await MapToDtoAsync(entity, ct));
    }

    private async Task<TeacherClassSubjectDto> MapToDtoAsync(TeacherClassSubject entity, CancellationToken ct)
    {
        var teacher = await _teacherRepository.GetByIdAsync(entity.TeacherId, ct);
        var section = await _sectionRepository.GetByIdAsync(entity.ClassSectionId, ct);
        var subject = await _subjectRepository.GetByIdAsync(entity.SubjectId, ct);
        var year = await _academicYearRepository.GetByIdAsync(entity.AcademicYearId, ct);

        string className = string.Empty;
        string sectionName = string.Empty;

        if (section is not null)
        {
            sectionName = section.SectionName.ToString();
            if (section.SchoolClass is not null)
                className = section.SchoolClass.Name;
        }

        return new TeacherClassSubjectDto
        {
            Id = entity.Id,
            TeacherId = entity.TeacherId,
            TeacherName = teacher?.FullName ?? string.Empty,
            ClassSectionId = entity.ClassSectionId,
            ClassName = className,
            SectionName = sectionName,
            SubjectId = entity.SubjectId,
            SubjectName = subject?.Name ?? string.Empty,
            AcademicYearId = entity.AcademicYearId,
            AcademicYearName = year?.Name ?? string.Empty,
            IsActive = entity.IsActive
        };
    }

    private async Task<IEnumerable<TeacherClassSubjectDto>> MapToDtosAsync(
        IEnumerable<TeacherClassSubject> items, CancellationToken ct)
    {
        var result = new List<TeacherClassSubjectDto>();
        foreach (var item in items)
            result.Add(await MapToDtoAsync(item, ct));
        return result;
    }
}
