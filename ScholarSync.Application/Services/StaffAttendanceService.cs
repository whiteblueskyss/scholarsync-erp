using FluentValidation;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.Attendance;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class StaffAttendanceService : IStaffAttendanceService
{
    private readonly IGenericRepository<StaffAttendance> _attendanceRepo;
    private readonly IGenericRepository<Staff> _staffRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateStaffAttendanceDto> _createValidator;
    private readonly IValidator<UpdateStaffAttendanceDto> _updateValidator;
    private readonly ILogger<StaffAttendanceService> _logger;

    public StaffAttendanceService(
        IGenericRepository<StaffAttendance> attendanceRepo,
        IGenericRepository<Staff> staffRepo,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateStaffAttendanceDto> createValidator,
        IValidator<UpdateStaffAttendanceDto> updateValidator,
        ILogger<StaffAttendanceService> logger)
    {
        _attendanceRepo = attendanceRepo;
        _staffRepo = staffRepo;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<Result<PagedResult<StaffAttendanceDto>>> GetByFilterAsync(StaffAttendanceFilterDto filter, CancellationToken ct = default)
    {
        var records = await _attendanceRepo.FindAsync(
            a => (!filter.StaffId.HasValue || a.StaffId == filter.StaffId.Value)
              && (!filter.DateFrom.HasValue || a.Date >= filter.DateFrom.Value)
              && (!filter.DateTo.HasValue || a.Date <= filter.DateTo.Value)
              && (!filter.Status.HasValue || a.Status == filter.Status.Value),
            ct);

        var ordered = records.OrderByDescending(a => a.Date).ThenBy(a => a.StaffId).ToList();
        var totalCount = ordered.Count;
        var items = ordered
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        var staffIds = items.Select(a => a.StaffId).Distinct().ToList();
        var staffMembers = (await _staffRepo.FindAsync(s => staffIds.Contains(s.Id), ct))
            .ToDictionary(s => s.Id, s => s.FullName);

        var dtos = items.Select(a => new StaffAttendanceDto
        {
            Id = a.Id,
            StaffId = a.StaffId,
            StaffName = staffMembers.TryGetValue(a.StaffId, out var name) ? name : null,
            Date = a.Date,
            Status = a.Status,
            Remarks = a.Remarks
        }).ToList();

        return Result<PagedResult<StaffAttendanceDto>>.Success(
            PagedResult<StaffAttendanceDto>.Create(dtos, totalCount, filter.PageNumber, filter.PageSize));
    }

    public async Task<Result<StaffAttendanceDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var record = await _attendanceRepo.GetByIdAsync(id, ct);
        if (record is null)
            return Result<StaffAttendanceDto>.Failure($"Staff attendance record with ID '{id}' was not found.", ErrorCodes.NotFound);

        var staff = await _staffRepo.GetByIdAsync(record.StaffId, ct);
        return Result<StaffAttendanceDto>.Success(MapToDto(record, staff?.FullName));
    }

    public async Task<Result<StaffAttendanceDto>> CreateAsync(CreateStaffAttendanceDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<StaffAttendanceDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var staff = await _staffRepo.GetByIdAsync(dto.StaffId, ct);
        if (staff is null)
            return Result<StaffAttendanceDto>.Failure(
                $"Staff member with ID '{dto.StaffId}' was not found.", ErrorCodes.NotFound);

        var duplicate = await _attendanceRepo.AnyAsync(
            a => a.StaffId == dto.StaffId && a.Date == dto.Date, ct);
        if (duplicate)
            return Result<StaffAttendanceDto>.Failure(
                "An attendance record already exists for this staff member on the given date.", ErrorCodes.Conflict);

        var entity = new StaffAttendance
        {
            StaffId = dto.StaffId,
            Date = dto.Date,
            Status = dto.Status,
            Remarks = dto.Remarks
        };

        await _attendanceRepo.AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Staff attendance created for staff {StaffId} on {Date}.", dto.StaffId, dto.Date);
        return Result<StaffAttendanceDto>.Success(MapToDto(entity, staff.FullName));
    }

    public async Task<Result<StaffAttendanceDto>> UpdateAsync(long id, UpdateStaffAttendanceDto dto, CancellationToken ct = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<StaffAttendanceDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var record = await _attendanceRepo.GetByIdAsync(id, ct);
        if (record is null)
            return Result<StaffAttendanceDto>.Failure($"Staff attendance record with ID '{id}' was not found.", ErrorCodes.NotFound);

        record.Status = dto.Status;
        record.Remarks = dto.Remarks;

        _attendanceRepo.Update(record);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Staff attendance {Id} updated.", id);

        var staff = await _staffRepo.GetByIdAsync(record.StaffId, ct);
        return Result<StaffAttendanceDto>.Success(MapToDto(record, staff?.FullName));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var record = await _attendanceRepo.GetByIdAsync(id, ct);
        if (record is null)
            return Result.Failure($"Staff attendance record with ID '{id}' was not found.", ErrorCodes.NotFound);

        _attendanceRepo.SoftDelete(record);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Staff attendance record {Id} soft-deleted.", id);
        return Result.Success();
    }

    private static StaffAttendanceDto MapToDto(StaffAttendance a, string? staffName)
        => new()
        {
            Id = a.Id,
            StaffId = a.StaffId,
            StaffName = staffName,
            Date = a.Date,
            Status = a.Status,
            Remarks = a.Remarks
        };
}
