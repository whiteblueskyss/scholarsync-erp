using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.SchoolClasses;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class SchoolClassService : ISchoolClassService
{
    private readonly IGenericRepository<SchoolClass> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<SchoolClassService> _logger;

    public SchoolClassService(
        IGenericRepository<SchoolClass> repository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        ILogger<SchoolClassService> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<SchoolClassDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var classes = await _repository.GetAllAsync(ct);
        return Result<IEnumerable<SchoolClassDto>>.Success(classes.Select(MapToDto));
    }

    public async Task<Result<SchoolClassDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var schoolClass = await _repository.GetByIdAsync(id, ct);
        if (schoolClass is null)
            return Result<SchoolClassDto>.Failure($"School class with ID '{id}' was not found.", ErrorCodes.NotFound);

        return Result<SchoolClassDto>.Success(MapToDto(schoolClass));
    }

    public async Task<Result<SchoolClassDto>> CreateAsync(CreateSchoolClassDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result<SchoolClassDto>.Failure("Class name is required.", ErrorCodes.ValidationFailed);

        if (dto.Capacity <= 0)
            return Result<SchoolClassDto>.Failure("Capacity must be greater than zero.", ErrorCodes.ValidationFailed);

        var levelExists = await _repository.AnyAsync(x => x.ClassLevel == dto.ClassLevel, ct);
        if (levelExists)
            return Result<SchoolClassDto>.Failure($"A class for level '{dto.ClassLevel}' already exists.", ErrorCodes.Conflict);

        var schoolClass = new SchoolClass
        {
            Name = dto.Name.Trim(),
            ClassLevel = dto.ClassLevel,
            Capacity = dto.Capacity
        };

        await _repository.AddAsync(schoolClass, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("School class created: {Name} (Level={Level}) by user {UserId}", schoolClass.Name, schoolClass.ClassLevel, _currentUser.UserId);

        return Result<SchoolClassDto>.Success(MapToDto(schoolClass));
    }

    public async Task<Result<SchoolClassDto>> UpdateAsync(long id, UpdateSchoolClassDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result<SchoolClassDto>.Failure("Class name is required.", ErrorCodes.ValidationFailed);

        if (dto.Capacity <= 0)
            return Result<SchoolClassDto>.Failure("Capacity must be greater than zero.", ErrorCodes.ValidationFailed);

        var schoolClass = await _repository.GetByIdAsync(id, ct);
        if (schoolClass is null)
            return Result<SchoolClassDto>.Failure($"School class with ID '{id}' was not found.", ErrorCodes.NotFound);

        var levelConflict = await _repository.AnyAsync(x => x.ClassLevel == dto.ClassLevel && x.Id != id, ct);
        if (levelConflict)
            return Result<SchoolClassDto>.Failure($"A class for level '{dto.ClassLevel}' already exists.", ErrorCodes.Conflict);

        schoolClass.Name = dto.Name.Trim();
        schoolClass.ClassLevel = dto.ClassLevel;
        schoolClass.Capacity = dto.Capacity;

        _repository.Update(schoolClass);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("School class updated: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result<SchoolClassDto>.Success(MapToDto(schoolClass));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var schoolClass = await _repository.GetByIdAsync(id, ct);
        if (schoolClass is null)
            return Result.Failure($"School class with ID '{id}' was not found.", ErrorCodes.NotFound);

        _repository.SoftDelete(schoolClass);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("School class soft-deleted: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result.Success();
    }

    private static SchoolClassDto MapToDto(SchoolClass schoolClass) => new()
    {
        Id = schoolClass.Id,
        Name = schoolClass.Name,
        ClassLevel = schoolClass.ClassLevel,
        Capacity = schoolClass.Capacity
    };
}
