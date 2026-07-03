using FluentValidation;
using Mapster;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.Common.Helpers;
using ScholarSync.Application.DTOs.Students;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISmsService _smsService;
    private readonly IValidator<CreateStudentDto> _createValidator;
    private readonly IValidator<UpdateStudentDto> _updateValidator;
    private readonly ILogger<StudentService> _logger;

    public StudentService(
        IStudentRepository studentRepository,
        IUnitOfWork unitOfWork,
        ISmsService smsService,
        IValidator<CreateStudentDto> createValidator,
        IValidator<UpdateStudentDto> updateValidator,
        ILogger<StudentService> logger)
    {
        _studentRepository = studentRepository;
        _unitOfWork = unitOfWork;
        _smsService = smsService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<Result<PagedResult<StudentDto>>> GetAllAsync(StudentFilterDto filter, CancellationToken ct = default)
    {
        var pagedStudents = await _studentRepository.GetPagedWithFiltersAsync(filter, ct);
        var result = pagedStudents.MapTo(MapToDto);
        return Result<PagedResult<StudentDto>>.Success(result);
    }

    public async Task<Result<StudentDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var student = await _studentRepository.GetWithDetailsAsync(id, ct);
        if (student is null)
            return Result<StudentDto>.Failure($"Student with ID '{id}' was not found.", ErrorCodes.NotFound);

        return Result<StudentDto>.Success(MapToDto(student));
    }

    public async Task<Result<StudentDto>> GetByStudentIdAsync(string studentId, CancellationToken ct = default)
    {
        var student = await _studentRepository.GetByStudentIdAsync(studentId, ct);
        if (student is null)
            return Result<StudentDto>.Failure($"Student with student ID '{studentId}' was not found.", ErrorCodes.NotFound);

        return Result<StudentDto>.Success(MapToDto(student));
    }

    public async Task<Result<StudentDto>> CreateAsync(CreateStudentDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<StudentDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            var emailUnique = await _studentRepository.IsEmailUniqueAsync(dto.Email, null, ct);
            if (!emailUnique)
                return Result<StudentDto>.Failure("A student with this email already exists.", ErrorCodes.Conflict);
        }

        await _unitOfWork.BeginTransactionAsync(ct);
        try
        {
            var admissionYear = dto.AdmissionDate.Year;
            var count = await _studentRepository.GetStudentCountByYearAsync(admissionYear, ct);
            var studentId = StudentIdGenerator.Generate(admissionYear, count + 1);

            var student = new Student
            {
                StudentId = studentId,
                FullName = dto.FullName,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                BloodGroup = dto.BloodGroup,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                BirthCertificateId = dto.NationalId,
                PermanentAddress = dto.PermanentAddress,
                CurrentAddress = dto.CurrentAddress,
                AdmissionDate = dto.AdmissionDate,
                IsActive = true,
                Guardians = dto.Guardians.Select(g => new Guardian
                {
                    FullName = g.FullName,
                    Relationship = g.Relationship,
                    PhoneNumber = g.PhoneNumber,
                    Email = g.Email ?? string.Empty,
                    Occupation = g.Occupation,
                    IsPrimary = g.IsPrimary
                }).ToList()
            };

            await _studentRepository.AddAsync(student, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitTransactionAsync(ct);

            _ = NotifyGuardianOnAdmissionAsync(student);

            _logger.LogInformation("Student created: {StudentId} - {FullName}", studentId, dto.FullName);

            var created = await _studentRepository.GetWithDetailsAsync(student.Id, ct);
            return Result<StudentDto>.Success(MapToDto(created!));
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(ct);
            _logger.LogError(ex, "Failed to create student: {FullName}", dto.FullName);
            return Result<StudentDto>.Failure("An error occurred while creating the student.", ErrorCodes.DatabaseError);
        }
    }

    public async Task<Result<StudentDto>> UpdateAsync(long id, UpdateStudentDto dto, CancellationToken ct = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<StudentDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var student = await _studentRepository.GetWithDetailsAsync(id, ct);
        if (student is null)
            return Result<StudentDto>.Failure($"Student with ID '{id}' was not found.", ErrorCodes.NotFound);

        if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email != student.Email)
        {
            var emailUnique = await _studentRepository.IsEmailUniqueAsync(dto.Email, id, ct);
            if (!emailUnique)
                return Result<StudentDto>.Failure("A student with this email already exists.", ErrorCodes.Conflict);
        }

        student.FullName = dto.FullName;
        student.DateOfBirth = dto.DateOfBirth;
        student.Gender = dto.Gender;
        student.BloodGroup = dto.BloodGroup;
        student.Email = dto.Email;
        student.PhoneNumber = dto.PhoneNumber;
        student.BirthCertificateId = dto.NationalId;
        student.PermanentAddress = dto.PermanentAddress;
        student.CurrentAddress = dto.CurrentAddress;
        student.IsActive = dto.IsActive;

        _studentRepository.Update(student);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Student updated: {StudentId}", student.StudentId);

        return Result<StudentDto>.Success(MapToDto(student));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var student = await _studentRepository.GetByIdAsync(id, ct);
        if (student is null)
            return Result.Failure($"Student with ID '{id}' was not found.", ErrorCodes.NotFound);

        _studentRepository.SoftDelete(student);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Student soft-deleted: {StudentId}", student.StudentId);

        return Result.Success();
    }

    public async Task<Result<StudentDto>> ToggleStatusAsync(long id, CancellationToken ct = default)
    {
        var student = await _studentRepository.GetWithDetailsAsync(id, ct);
        if (student is null)
            return Result<StudentDto>.Failure($"Student with ID '{id}' was not found.", ErrorCodes.NotFound);

        student.IsActive = !student.IsActive;

        _studentRepository.Update(student);
        await _unitOfWork.SaveChangesAsync(ct);

        var status = student.IsActive ? "activated" : "deactivated";
        _logger.LogInformation("Student {Status}: {StudentId}", status, student.StudentId);

        return Result<StudentDto>.Success(MapToDto(student));
    }

    private static StudentDto MapToDto(Student student)
    {
        var dto = student.Adapt<StudentDto>();
        dto.Guardians = student.Guardians
            .Select(g => g.Adapt<DTOs.Guardians.GuardianDto>())
            .ToList();
        return dto;
    }

    private async Task NotifyGuardianOnAdmissionAsync(Student student)
    {
        var primaryGuardian = student.Guardians.FirstOrDefault(g => g.IsPrimary);
        if (primaryGuardian is null) return;

        var message = $"Dear {primaryGuardian.FullName}, your ward {student.FullName} has been successfully admitted. " +
                      $"Student ID: {student.StudentId}. Welcome to our school family!";
        try
        {
            await _smsService.SendAsync(primaryGuardian.PhoneNumber, message);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send admission SMS to guardian: {Phone}", primaryGuardian.PhoneNumber);
        }
    }
}
