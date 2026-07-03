using FluentValidation;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.Attendance;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class TeacherAttendanceService : ITeacherAttendanceService
{
    private readonly IGenericRepository<TeacherAttendance> _attendanceRepo;
    private readonly IGenericRepository<Teacher> _teacherRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateTeacherAttendanceDto> _createValidator;
    private readonly IValidator<UpdateTeacherAttendanceDto> _updateValidator;
    private readonly ILogger<TeacherAttendanceService> _logger;

    public TeacherAttendanceService(
        IGenericRepository<TeacherAttendance> attendanceRepo,
        IGenericRepository<Teacher> teacherRepo,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateTeacherAttendanceDto> createValidator,
        IValidator<UpdateTeacherAttendanceDto> updateValidator,
        ILogger<TeacherAttendanceService> logger)
    {
        _attendanceRepo = attendanceRepo;
        _teacherRepo = teacherRepo;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<Result<PagedResult<TeacherAttendanceDto>>> GetByFilterAsync(TeacherAttendanceFilterDto filter, CancellationToken ct = default)
    {
        var records = await _attendanceRepo.FindAsync(
            a => (!filter.TeacherId.HasValue || a.TeacherId == filter.TeacherId.Value)
              && (!filter.DateFrom.HasValue || a.Date >= filter.DateFrom.Value)
              && (!filter.DateTo.HasValue || a.Date <= filter.DateTo.Value)
              && (!filter.Status.HasValue || a.Status == filter.Status.Value),
            ct);

        var ordered = records.OrderByDescending(a => a.Date).ThenBy(a => a.TeacherId).ToList();
        var totalCount = ordered.Count;
        var items = ordered
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        var teacherIds = items.Select(a => a.TeacherId).Distinct().ToList();
        var teachers = (await _teacherRepo.FindAsync(t => teacherIds.Contains(t.Id), ct))
            .ToDictionary(t => t.Id, t => t.FullName);

        var dtos = items.Select(a => new TeacherAttendanceDto
        {
            Id = a.Id,
            TeacherId = a.TeacherId,
            TeacherName = teachers.TryGetValue(a.TeacherId, out var name) ? name : null,
            Date = a.Date,
            Status = a.Status,
            Remarks = a.Remarks
        }).ToList();

        return Result<PagedResult<TeacherAttendanceDto>>.Success(
            PagedResult<TeacherAttendanceDto>.Create(dtos, totalCount, filter.PageNumber, filter.PageSize));
    }

    public async Task<Result<TeacherAttendanceDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var record = await _attendanceRepo.GetByIdAsync(id, ct);
        if (record is null)
            return Result<TeacherAttendanceDto>.Failure($"Teacher attendance record with ID '{id}' was not found.", ErrorCodes.NotFound);

        var teacher = await _teacherRepo.GetByIdAsync(record.TeacherId, ct);
        return Result<TeacherAttendanceDto>.Success(MapToDto(record, teacher?.FullName));
    }

    public async Task<Result<TeacherAttendanceDto>> CreateAsync(CreateTeacherAttendanceDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<TeacherAttendanceDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var teacher = await _teacherRepo.GetByIdAsync(dto.TeacherId, ct);
        if (teacher is null)
            return Result<TeacherAttendanceDto>.Failure(
                $"Teacher with ID '{dto.TeacherId}' was not found.", ErrorCodes.NotFound);

        var duplicate = await _attendanceRepo.AnyAsync(
            a => a.TeacherId == dto.TeacherId && a.Date == dto.Date, ct);
        if (duplicate)
            return Result<TeacherAttendanceDto>.Failure(
                "An attendance record already exists for this teacher on the given date.", ErrorCodes.Conflict);

        var entity = new TeacherAttendance
        {
            TeacherId = dto.TeacherId,
            Date = dto.Date,
            Status = dto.Status,
            Remarks = dto.Remarks
        };

        await _attendanceRepo.AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Teacher attendance created for teacher {TeacherId} on {Date}.", dto.TeacherId, dto.Date);
        return Result<TeacherAttendanceDto>.Success(MapToDto(entity, teacher.FullName));
    }

    public async Task<Result<TeacherAttendanceDto>> UpdateAsync(long id, UpdateTeacherAttendanceDto dto, CancellationToken ct = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<TeacherAttendanceDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var record = await _attendanceRepo.GetByIdAsync(id, ct);
        if (record is null)
            return Result<TeacherAttendanceDto>.Failure($"Teacher attendance record with ID '{id}' was not found.", ErrorCodes.NotFound);

        record.Status = dto.Status;
        record.Remarks = dto.Remarks;

        _attendanceRepo.Update(record);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Teacher attendance {Id} updated.", id);

        var teacher = await _teacherRepo.GetByIdAsync(record.TeacherId, ct);
        return Result<TeacherAttendanceDto>.Success(MapToDto(record, teacher?.FullName));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var record = await _attendanceRepo.GetByIdAsync(id, ct);
        if (record is null)
            return Result.Failure($"Teacher attendance record with ID '{id}' was not found.", ErrorCodes.NotFound);

        _attendanceRepo.SoftDelete(record);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Teacher attendance record {Id} soft-deleted.", id);
        return Result.Success();
    }

    private static TeacherAttendanceDto MapToDto(TeacherAttendance a, string? teacherName)
        => new()
        {
            Id = a.Id,
            TeacherId = a.TeacherId,
            TeacherName = teacherName,
            Date = a.Date,
            Status = a.Status,
            Remarks = a.Remarks
        };
}
