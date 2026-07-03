using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.AcademicYears;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class AcademicYearService : IAcademicYearService
{
    private readonly IGenericRepository<AcademicYear> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<AcademicYearService> _logger;

    public AcademicYearService(
        IGenericRepository<AcademicYear> repository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        ILogger<AcademicYearService> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<AcademicYearDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var years = await _repository.GetAllAsync(ct);
        var dtos = years.Select(MapToDto);
        return Result<IEnumerable<AcademicYearDto>>.Success(dtos);
    }

    public async Task<Result<AcademicYearDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var year = await _repository.GetByIdAsync(id, ct);
        if (year is null)
            return Result<AcademicYearDto>.Failure($"Academic year with ID '{id}' was not found.", ErrorCodes.NotFound);

        return Result<AcademicYearDto>.Success(MapToDto(year));
    }

    public async Task<Result<AcademicYearDto>> GetActiveAsync(CancellationToken ct = default)
    {
        var year = await _repository.FirstOrDefaultAsync(x => x.IsActive, ct);
        if (year is null)
            return Result<AcademicYearDto>.Failure("No active academic year is configured.", ErrorCodes.NotFound);

        return Result<AcademicYearDto>.Success(MapToDto(year));
    }

    public async Task<Result<AcademicYearDto>> CreateAsync(CreateAcademicYearDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result<AcademicYearDto>.Failure("Academic year name is required.", ErrorCodes.ValidationFailed);

        if (dto.EndDate <= dto.StartDate)
            return Result<AcademicYearDto>.Failure("End date must be after start date.", ErrorCodes.ValidationFailed);

        var nameExists = await _repository.AnyAsync(x => x.Name == dto.Name.Trim(), ct);
        if (nameExists)
            return Result<AcademicYearDto>.Failure($"An academic year with name '{dto.Name}' already exists.", ErrorCodes.Conflict);

        var year = new AcademicYear
        {
            Name = dto.Name.Trim(),
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            IsActive = false
        };

        await _repository.AddAsync(year, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Academic year created: {Name} by user {UserId}", year.Name, _currentUser.UserId);

        return Result<AcademicYearDto>.Success(MapToDto(year));
    }

    public async Task<Result<AcademicYearDto>> UpdateAsync(long id, UpdateAcademicYearDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result<AcademicYearDto>.Failure("Academic year name is required.", ErrorCodes.ValidationFailed);

        if (dto.EndDate <= dto.StartDate)
            return Result<AcademicYearDto>.Failure("End date must be after start date.", ErrorCodes.ValidationFailed);

        var year = await _repository.GetByIdAsync(id, ct);
        if (year is null)
            return Result<AcademicYearDto>.Failure($"Academic year with ID '{id}' was not found.", ErrorCodes.NotFound);

        var nameExists = await _repository.AnyAsync(x => x.Name == dto.Name.Trim() && x.Id != id, ct);
        if (nameExists)
            return Result<AcademicYearDto>.Failure($"An academic year with name '{dto.Name}' already exists.", ErrorCodes.Conflict);

        year.Name = dto.Name.Trim();
        year.StartDate = dto.StartDate;
        year.EndDate = dto.EndDate;

        _repository.Update(year);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Academic year updated: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result<AcademicYearDto>.Success(MapToDto(year));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var year = await _repository.GetByIdAsync(id, ct);
        if (year is null)
            return Result.Failure($"Academic year with ID '{id}' was not found.", ErrorCodes.NotFound);

        if (year.IsActive)
            return Result.Failure("Cannot delete the currently active academic year.", ErrorCodes.Conflict);

        _repository.SoftDelete(year);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Academic year soft-deleted: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result.Success();
    }

    public async Task<Result<AcademicYearDto>> SetActiveAsync(long id, CancellationToken ct = default)
    {
        var target = await _repository.GetByIdAsync(id, ct);
        if (target is null)
            return Result<AcademicYearDto>.Failure($"Academic year with ID '{id}' was not found.", ErrorCodes.NotFound);

        if (target.IsActive)
            return Result<AcademicYearDto>.Success(MapToDto(target));

        var allYears = await _repository.GetAllAsync(ct);
        foreach (var y in allYears.Where(y => y.IsActive))
        {
            y.IsActive = false;
            _repository.Update(y);
        }

        target.IsActive = true;
        _repository.Update(target);

        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Academic year set active: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result<AcademicYearDto>.Success(MapToDto(target));
    }

    private static AcademicYearDto MapToDto(AcademicYear year) => new()
    {
        Id = year.Id,
        Name = year.Name,
        StartDate = year.StartDate,
        EndDate = year.EndDate,
        IsActive = year.IsActive
    };
}
