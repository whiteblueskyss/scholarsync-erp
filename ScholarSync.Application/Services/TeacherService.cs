using FluentValidation;
using Mapster;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.Common.Helpers;
using ScholarSync.Application.DTOs.Teachers;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class TeacherService : ITeacherService
{
    private readonly ITeacherRepository _teacherRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateTeacherDto> _createValidator;
    private readonly IValidator<UpdateTeacherDto> _updateValidator;
    private readonly ILogger<TeacherService> _logger;

    public TeacherService(
        ITeacherRepository teacherRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateTeacherDto> createValidator,
        IValidator<UpdateTeacherDto> updateValidator,
        ILogger<TeacherService> logger)
    {
        _teacherRepository = teacherRepository;
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<Result<PagedResult<TeacherDto>>> GetAllAsync(TeacherFilterDto filter, CancellationToken ct = default)
    {
        var paged = await _teacherRepository.GetPagedWithFiltersAsync(filter, ct);
        var result = paged.MapTo(t => t.Adapt<TeacherDto>());
        return Result<PagedResult<TeacherDto>>.Success(result);
    }

    public async Task<Result<TeacherDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var teacher = await _teacherRepository.GetByIdAsync(id, ct);
        if (teacher is null)
            return Result<TeacherDto>.Failure($"Teacher with ID '{id}' was not found.", ErrorCodes.NotFound);

        return Result<TeacherDto>.Success(teacher.Adapt<TeacherDto>());
    }

    public async Task<Result<TeacherDto>> GetByEmployeeIdAsync(string employeeId, CancellationToken ct = default)
    {
        var teacher = await _teacherRepository.GetByEmployeeIdAsync(employeeId, ct);
        if (teacher is null)
            return Result<TeacherDto>.Failure($"Teacher with employee ID '{employeeId}' was not found.", ErrorCodes.NotFound);

        return Result<TeacherDto>.Success(teacher.Adapt<TeacherDto>());
    }

    public async Task<Result<TeacherDto>> CreateAsync(CreateTeacherDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<TeacherDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        string employeeId;
        if (!string.IsNullOrWhiteSpace(dto.EmployeeId))
        {
            var isUnique = await _teacherRepository.IsEmployeeIdUniqueAsync(dto.EmployeeId, null, ct);
            if (!isUnique)
                return Result<TeacherDto>.Failure($"Employee ID '{dto.EmployeeId}' is already in use.", ErrorCodes.Conflict);

            employeeId = dto.EmployeeId;
        }
        else
        {
            var year = dto.JoiningDate.Year;
            var count = await _teacherRepository.GetTeacherCountByYearAsync(year, ct);
            employeeId = EmployeeIdGenerator.GenerateTeacherId(year, count + 1);
        }

        var emailUnique = await _teacherRepository.IsEmailUniqueAsync(dto.Email, null, ct);
        if (!emailUnique)
            return Result<TeacherDto>.Failure("A teacher with this email already exists.", ErrorCodes.Conflict);

        var teacher = new Teacher
        {
            EmployeeId = employeeId,
            UserId = dto.UserId,
            Designation = dto.Designation,
            FullName = dto.FullName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
            BloodGroup = dto.BloodGroup,
            NationalId = dto.NationalId,
            PresentAddress = dto.PresentAddress,
            PermanentAddress = dto.PermanentAddress,
            EducationalQualification = dto.EducationalQualification,
            JoiningDate = dto.JoiningDate,
            EmploymentType = dto.EmploymentType,
            PhotoUrl = dto.PhotoUrl,
            IsActive = true
        };

        await _teacherRepository.AddAsync(teacher, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Teacher created: {EmployeeId} - {FullName}", teacher.EmployeeId, teacher.FullName);

        return Result<TeacherDto>.Success(teacher.Adapt<TeacherDto>());
    }

    public async Task<Result<TeacherDto>> UpdateAsync(long id, UpdateTeacherDto dto, CancellationToken ct = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<TeacherDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var teacher = await _teacherRepository.GetByIdAsync(id, ct);
        if (teacher is null)
            return Result<TeacherDto>.Failure($"Teacher with ID '{id}' was not found.", ErrorCodes.NotFound);

        if (!string.Equals(dto.Email, teacher.Email, StringComparison.OrdinalIgnoreCase))
        {
            var emailUnique = await _teacherRepository.IsEmailUniqueAsync(dto.Email, id, ct);
            if (!emailUnique)
                return Result<TeacherDto>.Failure("A teacher with this email already exists.", ErrorCodes.Conflict);
        }

        teacher.UserId = dto.UserId;
        teacher.Designation = dto.Designation;
        teacher.FullName = dto.FullName;
        teacher.Email = dto.Email;
        teacher.PhoneNumber = dto.PhoneNumber;
        teacher.DateOfBirth = dto.DateOfBirth;
        teacher.Gender = dto.Gender;
        teacher.BloodGroup = dto.BloodGroup;
        teacher.NationalId = dto.NationalId;
        teacher.PresentAddress = dto.PresentAddress;
        teacher.PermanentAddress = dto.PermanentAddress;
        teacher.EducationalQualification = dto.EducationalQualification;
        teacher.JoiningDate = dto.JoiningDate;
        teacher.EmploymentType = dto.EmploymentType;
        teacher.PhotoUrl = dto.PhotoUrl;
        teacher.IsActive = dto.IsActive;

        _teacherRepository.Update(teacher);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Teacher updated: {EmployeeId}", teacher.EmployeeId);

        return Result<TeacherDto>.Success(teacher.Adapt<TeacherDto>());
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var teacher = await _teacherRepository.GetByIdAsync(id, ct);
        if (teacher is null)
            return Result.Failure($"Teacher with ID '{id}' was not found.", ErrorCodes.NotFound);

        _teacherRepository.SoftDelete(teacher);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Teacher soft-deleted: {EmployeeId}", teacher.EmployeeId);

        return Result.Success();
    }

    public async Task<Result<TeacherDto>> ToggleStatusAsync(long id, CancellationToken ct = default)
    {
        var teacher = await _teacherRepository.GetByIdAsync(id, ct);
        if (teacher is null)
            return Result<TeacherDto>.Failure($"Teacher with ID '{id}' was not found.", ErrorCodes.NotFound);

        teacher.IsActive = !teacher.IsActive;

        _teacherRepository.Update(teacher);
        await _unitOfWork.SaveChangesAsync(ct);

        var status = teacher.IsActive ? "activated" : "deactivated";
        _logger.LogInformation("Teacher {Status}: {EmployeeId}", status, teacher.EmployeeId);

        return Result<TeacherDto>.Success(teacher.Adapt<TeacherDto>());
    }
}
