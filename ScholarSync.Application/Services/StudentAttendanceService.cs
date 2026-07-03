using FluentValidation;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.Attendance;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class StudentAttendanceService : IStudentAttendanceService
{
    private readonly IGenericRepository<StudentAttendance> _attendanceRepo;
    private readonly IGenericRepository<StudentEnrollment> _enrollmentRepo;
    private readonly IGenericRepository<ClassSection> _classSectionRepo;
    private readonly IGenericRepository<Teacher> _teacherRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateStudentAttendanceDto> _createValidator;
    private readonly IValidator<BulkStudentAttendanceDto> _bulkValidator;
    private readonly ILogger<StudentAttendanceService> _logger;

    public StudentAttendanceService(
        IGenericRepository<StudentAttendance> attendanceRepo,
        IGenericRepository<StudentEnrollment> enrollmentRepo,
        IGenericRepository<ClassSection> classSectionRepo,
        IGenericRepository<Teacher> teacherRepo,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateStudentAttendanceDto> createValidator,
        IValidator<BulkStudentAttendanceDto> bulkValidator,
        ILogger<StudentAttendanceService> logger)
    {
        _attendanceRepo = attendanceRepo;
        _enrollmentRepo = enrollmentRepo;
        _classSectionRepo = classSectionRepo;
        _teacherRepo = teacherRepo;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _bulkValidator = bulkValidator;
        _logger = logger;
    }

    public async Task<Result<PagedResult<StudentAttendanceDto>>> GetByFilterAsync(AttendanceFilterDto filter, CancellationToken ct = default)
    {
        var records = await _attendanceRepo.FindAsync(
            a => (!filter.ClassSectionId.HasValue || a.ClassSectionId == filter.ClassSectionId.Value)
              && (!filter.StudentEnrollmentId.HasValue || a.StudentEnrollmentId == filter.StudentEnrollmentId.Value)
              && (!filter.DateFrom.HasValue || a.Date >= filter.DateFrom.Value)
              && (!filter.DateTo.HasValue || a.Date <= filter.DateTo.Value)
              && (!filter.Status.HasValue || a.Status == filter.Status.Value),
            ct);

        var ordered = records.OrderByDescending(a => a.Date).ThenBy(a => a.StudentEnrollmentId).ToList();
        var totalCount = ordered.Count;
        var items = ordered
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        // Fetch related names in bulk
        var enrollmentIds = items.Select(a => a.StudentEnrollmentId).Distinct().ToList();
        var teacherIds = items.Where(a => a.RecordedByTeacherId.HasValue)
                              .Select(a => a.RecordedByTeacherId!.Value).Distinct().ToList();

        var enrollments = (await _enrollmentRepo.FindAsync(e => enrollmentIds.Contains(e.Id), ct)).ToList();
        var studentIds = enrollments.Select(e => e.StudentId).Distinct().ToList();

        // We need Student names — resolve via enrollment navigation will not be loaded, so we'll pull from
        // the enrollment entities which carry StudentId. We need a separate query for Student names.
        // Since IGenericRepository<Student> is not injected here, we embed names from what's available.
        // The enrollment entity does not carry FullName — we surface StudentEnrollmentId and TeacherName only.
        var teachers = teacherIds.Count > 0
            ? (await _teacherRepo.FindAsync(t => teacherIds.Contains(t.Id), ct)).ToList()
            : new List<Teacher>();

        var teacherMap = teachers.ToDictionary(t => t.Id, t => t.FullName);
        var enrollmentStudentMap = enrollments.ToDictionary(e => e.Id, e => e.RollNumber);

        var dtos = items.Select(a => new StudentAttendanceDto
        {
            Id = a.Id,
            StudentEnrollmentId = a.StudentEnrollmentId,
            ClassSectionId = a.ClassSectionId,
            RecordedByTeacherId = a.RecordedByTeacherId,
            StudentName = enrollmentStudentMap.TryGetValue(a.StudentEnrollmentId, out var roll) ? roll : null,
            RecordedByTeacherName = a.RecordedByTeacherId.HasValue && teacherMap.TryGetValue(a.RecordedByTeacherId.Value, out var tName) ? tName : null,
            Date = a.Date,
            Status = a.Status,
            Remarks = a.Remarks
        }).ToList();

        return Result<PagedResult<StudentAttendanceDto>>.Success(
            PagedResult<StudentAttendanceDto>.Create(dtos, totalCount, filter.PageNumber, filter.PageSize));
    }

    public async Task<Result<StudentAttendanceDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var record = await _attendanceRepo.GetByIdAsync(id, ct);
        if (record is null)
            return Result<StudentAttendanceDto>.Failure($"Student attendance record with ID '{id}' was not found.", ErrorCodes.NotFound);

        var enrollment = await _enrollmentRepo.GetByIdAsync(record.StudentEnrollmentId, ct);
        Teacher? teacher = record.RecordedByTeacherId.HasValue
            ? await _teacherRepo.GetByIdAsync(record.RecordedByTeacherId.Value, ct)
            : null;

        return Result<StudentAttendanceDto>.Success(MapToDto(record, enrollment?.RollNumber, teacher?.FullName));
    }

    public async Task<Result<StudentAttendanceDto>> CreateAsync(CreateStudentAttendanceDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<StudentAttendanceDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var enrollmentExists = await _enrollmentRepo.ExistsAsync(dto.StudentEnrollmentId, ct);
        if (!enrollmentExists)
            return Result<StudentAttendanceDto>.Failure(
                $"Student enrollment with ID '{dto.StudentEnrollmentId}' was not found.", ErrorCodes.NotFound);

        var classSectionExists = await _classSectionRepo.ExistsAsync(dto.ClassSectionId, ct);
        if (!classSectionExists)
            return Result<StudentAttendanceDto>.Failure(
                $"Class section with ID '{dto.ClassSectionId}' was not found.", ErrorCodes.NotFound);

        var duplicate = await _attendanceRepo.AnyAsync(
            a => a.StudentEnrollmentId == dto.StudentEnrollmentId && a.Date == dto.Date, ct);
        if (duplicate)
            return Result<StudentAttendanceDto>.Failure(
                "An attendance record already exists for this student on the given date.", ErrorCodes.Conflict);

        long? recordedByTeacherId = await ResolveTeacherIdAsync(ct);

        var entity = new StudentAttendance
        {
            StudentEnrollmentId = dto.StudentEnrollmentId,
            ClassSectionId = dto.ClassSectionId,
            RecordedByTeacherId = recordedByTeacherId,
            Date = dto.Date,
            Status = dto.Status,
            Remarks = dto.Remarks
        };

        await _attendanceRepo.AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Student attendance created for enrollment {EnrollmentId} on {Date}.",
            dto.StudentEnrollmentId, dto.Date);

        var enrollment = await _enrollmentRepo.GetByIdAsync(entity.StudentEnrollmentId, ct);
        Teacher? teacher = entity.RecordedByTeacherId.HasValue
            ? await _teacherRepo.GetByIdAsync(entity.RecordedByTeacherId.Value, ct)
            : null;

        return Result<StudentAttendanceDto>.Success(MapToDto(entity, enrollment?.RollNumber, teacher?.FullName));
    }

    public async Task<Result<IEnumerable<StudentAttendanceDto>>> BulkCreateAsync(BulkStudentAttendanceDto dto, CancellationToken ct = default)
    {
        var validation = await _bulkValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<IEnumerable<StudentAttendanceDto>>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var classSectionExists = await _classSectionRepo.ExistsAsync(dto.ClassSectionId, ct);
        if (!classSectionExists)
            return Result<IEnumerable<StudentAttendanceDto>>.Failure(
                $"Class section with ID '{dto.ClassSectionId}' was not found.", ErrorCodes.NotFound);

        var requestedEnrollmentIds = dto.Items.Select(i => i.StudentEnrollmentId).Distinct().ToList();
        var enrollments = (await _enrollmentRepo.FindAsync(
            e => requestedEnrollmentIds.Contains(e.Id), ct)).ToList();

        var missingIds = requestedEnrollmentIds.Except(enrollments.Select(e => e.Id)).ToList();
        if (missingIds.Count > 0)
            return Result<IEnumerable<StudentAttendanceDto>>.Failure(
                $"The following enrollment IDs were not found: {string.Join(", ", missingIds)}.",
                ErrorCodes.NotFound);

        long? recordedByTeacherId = await ResolveTeacherIdAsync(ct);

        // Load existing records for this class-section + date to support upsert
        var existingRecords = (await _attendanceRepo.FindAsync(
            a => a.ClassSectionId == dto.ClassSectionId
              && a.Date == dto.Date
              && requestedEnrollmentIds.Contains(a.StudentEnrollmentId),
            ct)).ToList();

        var existingByEnrollment = existingRecords.ToDictionary(a => a.StudentEnrollmentId);

        var toAdd = new List<StudentAttendance>();

        foreach (var item in dto.Items)
        {
            if (existingByEnrollment.TryGetValue(item.StudentEnrollmentId, out var existing))
            {
                existing.Status = item.Status;
                existing.Remarks = item.Remarks;
                existing.RecordedByTeacherId = recordedByTeacherId;
                _attendanceRepo.Update(existing);
            }
            else
            {
                var entity = new StudentAttendance
                {
                    StudentEnrollmentId = item.StudentEnrollmentId,
                    ClassSectionId = dto.ClassSectionId,
                    RecordedByTeacherId = recordedByTeacherId,
                    Date = dto.Date,
                    Status = item.Status,
                    Remarks = item.Remarks
                };
                toAdd.Add(entity);
            }
        }

        if (toAdd.Count > 0)
            await _attendanceRepo.AddRangeAsync(toAdd, ct);

        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Bulk student attendance processed for class section {ClassSectionId} on {Date}. Added: {Added}, Updated: {Updated}.",
            dto.ClassSectionId, dto.Date, toAdd.Count, existingRecords.Count);

        var teacherName = recordedByTeacherId.HasValue
            ? (await _teacherRepo.GetByIdAsync(recordedByTeacherId.Value, ct))?.FullName
            : null;

        var enrollmentRollMap = enrollments.ToDictionary(e => e.Id, e => e.RollNumber);

        var allProcessed = existingRecords
            .Concat(toAdd)
            .Select(a => MapToDto(
                a,
                enrollmentRollMap.TryGetValue(a.StudentEnrollmentId, out var roll) ? roll : null,
                teacherName))
            .ToList();

        return Result<IEnumerable<StudentAttendanceDto>>.Success(allProcessed);
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var record = await _attendanceRepo.GetByIdAsync(id, ct);
        if (record is null)
            return Result.Failure($"Student attendance record with ID '{id}' was not found.", ErrorCodes.NotFound);

        _attendanceRepo.SoftDelete(record);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Student attendance record {Id} soft-deleted.", id);
        return Result.Success();
    }

    private async Task<long?> ResolveTeacherIdAsync(CancellationToken ct)
    {
        if (_currentUser.Role != "Teacher" || !_currentUser.UserId.HasValue)
            return null;

        var teacher = await _teacherRepo.FirstOrDefaultAsync(t => t.UserId == _currentUser.UserId.Value, ct);
        return teacher?.Id;
    }

    private static StudentAttendanceDto MapToDto(StudentAttendance a, string? studentName, string? teacherName)
        => new()
        {
            Id = a.Id,
            StudentEnrollmentId = a.StudentEnrollmentId,
            ClassSectionId = a.ClassSectionId,
            RecordedByTeacherId = a.RecordedByTeacherId,
            StudentName = studentName,
            RecordedByTeacherName = teacherName,
            Date = a.Date,
            Status = a.Status,
            Remarks = a.Remarks
        };
}
