using FluentValidation;
using Mapster;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.Common.Helpers;
using ScholarSync.Application.DTOs.Staff;
using StaffEntity = ScholarSync.Domain.Entities.Staff;

namespace ScholarSync.Application.Services;

public class StaffService : IStaffService
{
    private readonly IStaffRepository _staffRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateStaffDto> _createValidator;
    private readonly IValidator<UpdateStaffDto> _updateValidator;
    private readonly ILogger<StaffService> _logger;

    public StaffService(
        IStaffRepository staffRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateStaffDto> createValidator,
        IValidator<UpdateStaffDto> updateValidator,
        ILogger<StaffService> logger)
    {
        _staffRepository = staffRepository;
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<Result<PagedResult<StaffDto>>> GetAllAsync(StaffFilterDto filter, CancellationToken ct = default)
    {
        var paged = await _staffRepository.GetPagedWithFiltersAsync(filter, ct);
        var result = paged.MapTo(s => s.Adapt<StaffDto>());
        return Result<PagedResult<StaffDto>>.Success(result);
    }

    public async Task<Result<StaffDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var staff = await _staffRepository.GetByIdAsync(id, ct);
        if (staff is null)
            return Result<StaffDto>.Failure($"Staff member with ID '{id}' was not found.", ErrorCodes.NotFound);

        return Result<StaffDto>.Success(staff.Adapt<StaffDto>());
    }

    public async Task<Result<StaffDto>> GetByEmployeeIdAsync(string employeeId, CancellationToken ct = default)
    {
        var staff = await _staffRepository.GetByEmployeeIdAsync(employeeId, ct);
        if (staff is null)
            return Result<StaffDto>.Failure($"Staff member with employee ID '{employeeId}' was not found.", ErrorCodes.NotFound);

        return Result<StaffDto>.Success(staff.Adapt<StaffDto>());
    }

    public async Task<Result<StaffDto>> CreateAsync(CreateStaffDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<StaffDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        string employeeId;
        if (!string.IsNullOrWhiteSpace(dto.EmployeeId))
        {
            var isUnique = await _staffRepository.IsEmployeeIdUniqueAsync(dto.EmployeeId, null, ct);
            if (!isUnique)
                return Result<StaffDto>.Failure($"Employee ID '{dto.EmployeeId}' is already in use.", ErrorCodes.Conflict);

            employeeId = dto.EmployeeId;
        }
        else
        {
            var year = dto.JoiningDate.Year;
            var count = await _staffRepository.GetStaffCountByYearAsync(year, ct);
            employeeId = EmployeeIdGenerator.GenerateStaffId(year, count + 1);
        }

        var emailUnique = await _staffRepository.IsEmailUniqueAsync(dto.Email, null, ct);
        if (!emailUnique)
            return Result<StaffDto>.Failure("A staff member with this email already exists.", ErrorCodes.Conflict);

        var staff = new StaffEntity
        {
            EmployeeId = employeeId,
            UserId = dto.UserId,
            FullName = dto.FullName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
            Designation = dto.Designation,
            Department = dto.Department,
            JoiningDate = dto.JoiningDate,
            EmploymentType = dto.EmploymentType,
            NationalId = dto.NationalId,
            PresentAddress = dto.PresentAddress,
            PermanentAddress = dto.PermanentAddress,
            PhotoUrl = dto.PhotoUrl,
            IsActive = true
        };

        await _staffRepository.AddAsync(staff, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Staff member created: {EmployeeId} - {FullName}", staff.EmployeeId, staff.FullName);

        return Result<StaffDto>.Success(staff.Adapt<StaffDto>());
    }

    public async Task<Result<StaffDto>> UpdateAsync(long id, UpdateStaffDto dto, CancellationToken ct = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<StaffDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var staff = await _staffRepository.GetByIdAsync(id, ct);
        if (staff is null)
            return Result<StaffDto>.Failure($"Staff member with ID '{id}' was not found.", ErrorCodes.NotFound);

        if (!string.Equals(dto.Email, staff.Email, StringComparison.OrdinalIgnoreCase))
        {
            var emailUnique = await _staffRepository.IsEmailUniqueAsync(dto.Email, id, ct);
            if (!emailUnique)
                return Result<StaffDto>.Failure("A staff member with this email already exists.", ErrorCodes.Conflict);
        }

        staff.UserId = dto.UserId;
        staff.FullName = dto.FullName;
        staff.Email = dto.Email;
        staff.PhoneNumber = dto.PhoneNumber;
        staff.DateOfBirth = dto.DateOfBirth;
        staff.Gender = dto.Gender;
        staff.Designation = dto.Designation;
        staff.Department = dto.Department;
        staff.JoiningDate = dto.JoiningDate;
        staff.EmploymentType = dto.EmploymentType;
        staff.NationalId = dto.NationalId;
        staff.PresentAddress = dto.PresentAddress;
        staff.PermanentAddress = dto.PermanentAddress;
        staff.PhotoUrl = dto.PhotoUrl;
        staff.IsActive = dto.IsActive;

        _staffRepository.Update(staff);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Staff member updated: {EmployeeId}", staff.EmployeeId);

        return Result<StaffDto>.Success(staff.Adapt<StaffDto>());
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var staff = await _staffRepository.GetByIdAsync(id, ct);
        if (staff is null)
            return Result.Failure($"Staff member with ID '{id}' was not found.", ErrorCodes.NotFound);

        _staffRepository.SoftDelete(staff);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Staff member soft-deleted: {EmployeeId}", staff.EmployeeId);

        return Result.Success();
    }

    public async Task<Result<StaffDto>> ToggleStatusAsync(long id, CancellationToken ct = default)
    {
        var staff = await _staffRepository.GetByIdAsync(id, ct);
        if (staff is null)
            return Result<StaffDto>.Failure($"Staff member with ID '{id}' was not found.", ErrorCodes.NotFound);

        staff.IsActive = !staff.IsActive;

        _staffRepository.Update(staff);
        await _unitOfWork.SaveChangesAsync(ct);

        var status = staff.IsActive ? "activated" : "deactivated";
        _logger.LogInformation("Staff member {Status}: {EmployeeId}", status, staff.EmployeeId);

        return Result<StaffDto>.Success(staff.Adapt<StaffDto>());
    }
}
