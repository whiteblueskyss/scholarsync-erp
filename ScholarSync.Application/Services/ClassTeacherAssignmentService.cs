using FluentValidation;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.ClassTeacherAssignments;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class ClassTeacherAssignmentService : IClassTeacherAssignmentService
{
    private readonly IGenericRepository<ClassTeacherAssignment> _assignmentRepository;
    private readonly IGenericRepository<Teacher> _teacherRepository;
    private readonly IGenericRepository<ClassSection> _sectionRepository;
    private readonly IGenericRepository<AcademicYear> _academicYearRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateClassTeacherAssignmentDto> _createValidator;
    private readonly ILogger<ClassTeacherAssignmentService> _logger;

    public ClassTeacherAssignmentService(
        IGenericRepository<ClassTeacherAssignment> assignmentRepository,
        IGenericRepository<Teacher> teacherRepository,
        IGenericRepository<ClassSection> sectionRepository,
        IGenericRepository<AcademicYear> academicYearRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateClassTeacherAssignmentDto> createValidator,
        ILogger<ClassTeacherAssignmentService> logger)
    {
        _assignmentRepository = assignmentRepository;
        _teacherRepository = teacherRepository;
        _sectionRepository = sectionRepository;
        _academicYearRepository = academicYearRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<ClassTeacherAssignmentDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var assignments = await _assignmentRepository.GetAllAsync(ct);
        var dtos = await MapToDtosAsync(assignments, ct);
        return Result<IEnumerable<ClassTeacherAssignmentDto>>.Success(dtos);
    }

    public async Task<Result<ClassTeacherAssignmentDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var assignment = await _assignmentRepository.GetByIdAsync(id, ct);
        if (assignment is null)
            return Result<ClassTeacherAssignmentDto>.Failure(
                $"Class teacher assignment with ID '{id}' was not found.", ErrorCodes.NotFound);

        return Result<ClassTeacherAssignmentDto>.Success(await MapToDtoAsync(assignment, ct));
    }

    public async Task<Result<IEnumerable<ClassTeacherAssignmentDto>>> GetBySectionAsync(long sectionId, long yearId, CancellationToken ct = default)
    {
        var assignments = await _assignmentRepository.FindAsync(
            a => a.ClassSectionId == sectionId && a.AcademicYearId == yearId, ct);
        var dtos = await MapToDtosAsync(assignments, ct);
        return Result<IEnumerable<ClassTeacherAssignmentDto>>.Success(dtos);
    }

    public async Task<Result<IEnumerable<ClassTeacherAssignmentDto>>> GetByTeacherAsync(long teacherId, CancellationToken ct = default)
    {
        var assignments = await _assignmentRepository.FindAsync(a => a.TeacherId == teacherId, ct);
        var dtos = await MapToDtosAsync(assignments, ct);
        return Result<IEnumerable<ClassTeacherAssignmentDto>>.Success(dtos);
    }

    public async Task<Result<ClassTeacherAssignmentDto>> CreateAsync(CreateClassTeacherAssignmentDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<ClassTeacherAssignmentDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var teacherExists = await _teacherRepository.ExistsAsync(dto.TeacherId, ct);
        if (!teacherExists)
            return Result<ClassTeacherAssignmentDto>.Failure(
                $"Teacher with ID '{dto.TeacherId}' was not found.", ErrorCodes.NotFound);

        var sectionExists = await _sectionRepository.ExistsAsync(dto.ClassSectionId, ct);
        if (!sectionExists)
            return Result<ClassTeacherAssignmentDto>.Failure(
                $"Class section with ID '{dto.ClassSectionId}' was not found.", ErrorCodes.NotFound);

        var yearExists = await _academicYearRepository.ExistsAsync(dto.AcademicYearId, ct);
        if (!yearExists)
            return Result<ClassTeacherAssignmentDto>.Failure(
                $"Academic year with ID '{dto.AcademicYearId}' was not found.", ErrorCodes.NotFound);

        var alreadyAssigned = await _assignmentRepository.AnyAsync(
            a => a.ClassSectionId == dto.ClassSectionId && a.AcademicYearId == dto.AcademicYearId, ct);
        if (alreadyAssigned)
            return Result<ClassTeacherAssignmentDto>.Failure(
                "A class teacher is already assigned to this section for the selected academic year.",
                ErrorCodes.Conflict);

        var assignment = new ClassTeacherAssignment
        {
            TeacherId = dto.TeacherId,
            ClassSectionId = dto.ClassSectionId,
            AcademicYearId = dto.AcademicYearId,
            AssignedDate = dto.AssignedDate
        };

        try
        {
            await _assignmentRepository.AddAsync(assignment, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation(
                "Class teacher assignment created: Teacher {TeacherId} assigned to Section {SectionId} for Year {YearId}",
                dto.TeacherId, dto.ClassSectionId, dto.AcademicYearId);

            var created = await _assignmentRepository.GetByIdAsync(assignment.Id, ct);
            return Result<ClassTeacherAssignmentDto>.Success(await MapToDtoAsync(created!, ct));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create class teacher assignment for Teacher {TeacherId}", dto.TeacherId);
            return Result<ClassTeacherAssignmentDto>.Failure(
                "An error occurred while creating the class teacher assignment.", ErrorCodes.DatabaseError);
        }
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var assignment = await _assignmentRepository.GetByIdAsync(id, ct);
        if (assignment is null)
            return Result.Failure($"Class teacher assignment with ID '{id}' was not found.", ErrorCodes.NotFound);

        _assignmentRepository.SoftDelete(assignment);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Class teacher assignment {AssignmentId} soft-deleted.", id);
        return Result.Success();
    }

    private async Task<ClassTeacherAssignmentDto> MapToDtoAsync(ClassTeacherAssignment assignment, CancellationToken ct)
    {
        var teacher = await _teacherRepository.GetByIdAsync(assignment.TeacherId, ct);
        var section = await _sectionRepository.GetByIdAsync(assignment.ClassSectionId, ct);
        var year = await _academicYearRepository.GetByIdAsync(assignment.AcademicYearId, ct);

        string className = string.Empty;
        string sectionName = string.Empty;

        if (section is not null)
        {
            sectionName = section.SectionName.ToString();
            if (section.SchoolClass is not null)
                className = section.SchoolClass.Name;
        }

        return new ClassTeacherAssignmentDto
        {
            Id = assignment.Id,
            TeacherId = assignment.TeacherId,
            TeacherName = teacher?.FullName ?? string.Empty,
            ClassSectionId = assignment.ClassSectionId,
            ClassName = className,
            SectionName = sectionName,
            AcademicYearId = assignment.AcademicYearId,
            AcademicYearName = year?.Name ?? string.Empty,
            AssignedDate = assignment.AssignedDate
        };
    }

    private async Task<IEnumerable<ClassTeacherAssignmentDto>> MapToDtosAsync(
        IEnumerable<ClassTeacherAssignment> assignments, CancellationToken ct)
    {
        var result = new List<ClassTeacherAssignmentDto>();
        foreach (var assignment in assignments)
            result.Add(await MapToDtoAsync(assignment, ct));
        return result;
    }
}
