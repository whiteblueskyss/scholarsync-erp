using FluentValidation;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.Enrollments;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class StudentEnrollmentService : IStudentEnrollmentService
{
    private readonly IGenericRepository<StudentEnrollment> _enrollmentRepository;
    private readonly IGenericRepository<Student> _studentRepository;
    private readonly IGenericRepository<ClassSection> _sectionRepository;
    private readonly IGenericRepository<AcademicYear> _academicYearRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateEnrollmentDto> _createValidator;
    private readonly IValidator<UpdateEnrollmentDto> _updateValidator;
    private readonly ILogger<StudentEnrollmentService> _logger;

    public StudentEnrollmentService(
        IGenericRepository<StudentEnrollment> enrollmentRepository,
        IGenericRepository<Student> studentRepository,
        IGenericRepository<ClassSection> sectionRepository,
        IGenericRepository<AcademicYear> academicYearRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateEnrollmentDto> createValidator,
        IValidator<UpdateEnrollmentDto> updateValidator,
        ILogger<StudentEnrollmentService> logger)
    {
        _enrollmentRepository = enrollmentRepository;
        _studentRepository = studentRepository;
        _sectionRepository = sectionRepository;
        _academicYearRepository = academicYearRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<EnrollmentDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var enrollments = await _enrollmentRepository.GetAllAsync(ct);
        var dtos = await MapToDtosAsync(enrollments, ct);
        return Result<IEnumerable<EnrollmentDto>>.Success(dtos);
    }

    public async Task<Result<EnrollmentDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var enrollment = await _enrollmentRepository.GetByIdAsync(id, ct);
        if (enrollment is null)
            return Result<EnrollmentDto>.Failure($"Enrollment with ID '{id}' was not found.", ErrorCodes.NotFound);

        var dto = await MapToDtoAsync(enrollment, ct);
        return Result<EnrollmentDto>.Success(dto);
    }

    public async Task<Result<IEnumerable<EnrollmentDto>>> GetByStudentAsync(long studentId, CancellationToken ct = default)
    {
        var enrollments = await _enrollmentRepository.FindAsync(e => e.StudentId == studentId, ct);
        var dtos = await MapToDtosAsync(enrollments, ct);
        return Result<IEnumerable<EnrollmentDto>>.Success(dtos);
    }

    public async Task<Result<IEnumerable<EnrollmentDto>>> GetBySectionAsync(long classSectionId, long academicYearId, CancellationToken ct = default)
    {
        var enrollments = await _enrollmentRepository.FindAsync(
            e => e.ClassSectionId == classSectionId && e.AcademicYearId == academicYearId, ct);
        var dtos = await MapToDtosAsync(enrollments, ct);
        return Result<IEnumerable<EnrollmentDto>>.Success(dtos);
    }

    public async Task<Result<EnrollmentDto>> CreateAsync(CreateEnrollmentDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<EnrollmentDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var studentExists = await _studentRepository.ExistsAsync(dto.StudentId, ct);
        if (!studentExists)
            return Result<EnrollmentDto>.Failure($"Student with ID '{dto.StudentId}' was not found.", ErrorCodes.NotFound);

        var sectionExists = await _sectionRepository.ExistsAsync(dto.ClassSectionId, ct);
        if (!sectionExists)
            return Result<EnrollmentDto>.Failure($"Class section with ID '{dto.ClassSectionId}' was not found.", ErrorCodes.NotFound);

        var yearExists = await _academicYearRepository.ExistsAsync(dto.AcademicYearId, ct);
        if (!yearExists)
            return Result<EnrollmentDto>.Failure($"Academic year with ID '{dto.AcademicYearId}' was not found.", ErrorCodes.NotFound);

        var alreadyEnrolled = await _enrollmentRepository.AnyAsync(
            e => e.StudentId == dto.StudentId && e.AcademicYearId == dto.AcademicYearId, ct);
        if (alreadyEnrolled)
            return Result<EnrollmentDto>.Failure(
                "Student is already enrolled for this academic year.", ErrorCodes.Conflict);

        var rollTaken = await _enrollmentRepository.AnyAsync(
            e => e.ClassSectionId == dto.ClassSectionId
              && e.AcademicYearId == dto.AcademicYearId
              && e.RollNumber == dto.RollNumber, ct);
        if (rollTaken)
            return Result<EnrollmentDto>.Failure(
                "Roll number is already assigned to another student in this section for the selected academic year.",
                ErrorCodes.Conflict);

        var enrollment = new StudentEnrollment
        {
            StudentId = dto.StudentId,
            ClassSectionId = dto.ClassSectionId,
            AcademicYearId = dto.AcademicYearId,
            RollNumber = dto.RollNumber,
            EnrollmentDate = dto.EnrollmentDate,
            IsActive = true
        };

        try
        {
            await _enrollmentRepository.AddAsync(enrollment, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            _logger.LogInformation(
                "Enrollment created: Student {StudentId} enrolled in Section {SectionId} for Year {YearId}",
                dto.StudentId, dto.ClassSectionId, dto.AcademicYearId);

            var created = await _enrollmentRepository.GetByIdAsync(enrollment.Id, ct);
            return Result<EnrollmentDto>.Success(await MapToDtoAsync(created!, ct));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create enrollment for Student {StudentId}", dto.StudentId);
            return Result<EnrollmentDto>.Failure("An error occurred while creating the enrollment.", ErrorCodes.DatabaseError);
        }
    }

    public async Task<Result<EnrollmentDto>> UpdateAsync(long id, UpdateEnrollmentDto dto, CancellationToken ct = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<EnrollmentDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var enrollment = await _enrollmentRepository.GetByIdAsync(id, ct);
        if (enrollment is null)
            return Result<EnrollmentDto>.Failure($"Enrollment with ID '{id}' was not found.", ErrorCodes.NotFound);

        if (enrollment.RollNumber != dto.RollNumber)
        {
            var rollTaken = await _enrollmentRepository.AnyAsync(
                e => e.Id != id
                  && e.ClassSectionId == enrollment.ClassSectionId
                  && e.AcademicYearId == enrollment.AcademicYearId
                  && e.RollNumber == dto.RollNumber, ct);
            if (rollTaken)
                return Result<EnrollmentDto>.Failure(
                    "Roll number is already assigned to another student in this section for the selected academic year.",
                    ErrorCodes.Conflict);
        }

        enrollment.RollNumber = dto.RollNumber;
        enrollment.IsActive = dto.IsActive;

        _enrollmentRepository.Update(enrollment);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Enrollment {EnrollmentId} updated.", id);

        return Result<EnrollmentDto>.Success(await MapToDtoAsync(enrollment, ct));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var enrollment = await _enrollmentRepository.GetByIdAsync(id, ct);
        if (enrollment is null)
            return Result.Failure($"Enrollment with ID '{id}' was not found.", ErrorCodes.NotFound);

        _enrollmentRepository.SoftDelete(enrollment);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Enrollment {EnrollmentId} soft-deleted.", id);
        return Result.Success();
    }

    private async Task<EnrollmentDto> MapToDtoAsync(StudentEnrollment enrollment, CancellationToken ct)
    {
        var student = await _studentRepository.GetByIdAsync(enrollment.StudentId, ct);
        var section = await _sectionRepository.GetByIdAsync(enrollment.ClassSectionId, ct);
        var year = await _academicYearRepository.GetByIdAsync(enrollment.AcademicYearId, ct);

        string className = string.Empty;
        string sectionName = string.Empty;

        if (section is not null)
        {
            sectionName = section.SectionName.ToString();
            var schoolClass = section.SchoolClass;
            if (schoolClass is not null)
                className = schoolClass.Name;
        }

        return new EnrollmentDto
        {
            Id = enrollment.Id,
            StudentId = enrollment.StudentId,
            StudentName = student?.FullName ?? string.Empty,
            StudentCode = student?.StudentId ?? string.Empty,
            ClassSectionId = enrollment.ClassSectionId,
            ClassName = className,
            SectionName = sectionName,
            AcademicYearId = enrollment.AcademicYearId,
            AcademicYearName = year?.Name ?? string.Empty,
            RollNumber = enrollment.RollNumber,
            EnrollmentDate = enrollment.EnrollmentDate,
            IsActive = enrollment.IsActive
        };
    }

    private async Task<IEnumerable<EnrollmentDto>> MapToDtosAsync(IEnumerable<StudentEnrollment> enrollments, CancellationToken ct)
    {
        var result = new List<EnrollmentDto>();
        foreach (var enrollment in enrollments)
            result.Add(await MapToDtoAsync(enrollment, ct));
        return result;
    }
}
