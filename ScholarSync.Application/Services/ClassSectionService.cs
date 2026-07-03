using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.ClassSections;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class ClassSectionService : IClassSectionService
{
    private readonly IGenericRepository<ClassSection> _repository;
    private readonly IGenericRepository<SchoolClass> _classRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<ClassSectionService> _logger;

    public ClassSectionService(
        IGenericRepository<ClassSection> repository,
        IGenericRepository<SchoolClass> classRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        ILogger<ClassSectionService> logger)
    {
        _repository = repository;
        _classRepository = classRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<ClassSectionDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var sections = await _repository.FindAsync(_ => true, ct);
        var classes = await _classRepository.GetAllAsync(ct);
        var classMap = classes.ToDictionary(c => c.Id, c => c.Name);

        return Result<IEnumerable<ClassSectionDto>>.Success(sections.Select(s => MapToDto(s, classMap)));
    }

    public async Task<Result<ClassSectionDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var section = await _repository.GetByIdAsync(id, ct);
        if (section is null)
            return Result<ClassSectionDto>.Failure($"Class section with ID '{id}' was not found.", ErrorCodes.NotFound);

        var schoolClass = await _classRepository.GetByIdAsync(section.ClassId, ct);
        return Result<ClassSectionDto>.Success(MapToDto(section, schoolClass?.Name ?? string.Empty));
    }

    public async Task<Result<IEnumerable<ClassSectionDto>>> GetByClassIdAsync(long classId, CancellationToken ct = default)
    {
        var classExists = await _classRepository.ExistsAsync(classId, ct);
        if (!classExists)
            return Result<IEnumerable<ClassSectionDto>>.Failure($"School class with ID '{classId}' was not found.", ErrorCodes.NotFound);

        var sections = await _repository.FindAsync(s => s.ClassId == classId, ct);
        var schoolClass = await _classRepository.GetByIdAsync(classId, ct);
        var className = schoolClass?.Name ?? string.Empty;

        return Result<IEnumerable<ClassSectionDto>>.Success(sections.Select(s => MapToDto(s, className)));
    }

    public async Task<Result<ClassSectionDto>> CreateAsync(CreateClassSectionDto dto, CancellationToken ct = default)
    {
        if (dto.Capacity <= 0)
            return Result<ClassSectionDto>.Failure("Capacity must be greater than zero.", ErrorCodes.ValidationFailed);

        var schoolClass = await _classRepository.GetByIdAsync(dto.ClassId, ct);
        if (schoolClass is null)
            return Result<ClassSectionDto>.Failure($"School class with ID '{dto.ClassId}' was not found.", ErrorCodes.NotFound);

        var duplicate = await _repository.AnyAsync(s => s.ClassId == dto.ClassId && s.SectionName == dto.SectionName, ct);
        if (duplicate)
            return Result<ClassSectionDto>.Failure(
                $"Section '{dto.SectionName}' already exists for this class.", ErrorCodes.Conflict);

        var section = new ClassSection
        {
            ClassId = dto.ClassId,
            SectionName = dto.SectionName,
            RoomNumber = dto.RoomNumber?.Trim(),
            Capacity = dto.Capacity
        };

        await _repository.AddAsync(section, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Class section created: Class={ClassId} Section={Section} by user {UserId}",
            dto.ClassId, dto.SectionName, _currentUser.UserId);

        return Result<ClassSectionDto>.Success(MapToDto(section, schoolClass.Name));
    }

    public async Task<Result<ClassSectionDto>> UpdateAsync(long id, UpdateClassSectionDto dto, CancellationToken ct = default)
    {
        if (dto.Capacity <= 0)
            return Result<ClassSectionDto>.Failure("Capacity must be greater than zero.", ErrorCodes.ValidationFailed);

        var section = await _repository.GetByIdAsync(id, ct);
        if (section is null)
            return Result<ClassSectionDto>.Failure($"Class section with ID '{id}' was not found.", ErrorCodes.NotFound);

        var duplicate = await _repository.AnyAsync(
            s => s.ClassId == section.ClassId && s.SectionName == dto.SectionName && s.Id != id, ct);
        if (duplicate)
            return Result<ClassSectionDto>.Failure(
                $"Section '{dto.SectionName}' already exists for this class.", ErrorCodes.Conflict);

        section.SectionName = dto.SectionName;
        section.RoomNumber = dto.RoomNumber?.Trim();
        section.Capacity = dto.Capacity;

        _repository.Update(section);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Class section updated: {Id} by user {UserId}", id, _currentUser.UserId);

        var schoolClass = await _classRepository.GetByIdAsync(section.ClassId, ct);
        return Result<ClassSectionDto>.Success(MapToDto(section, schoolClass?.Name ?? string.Empty));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var section = await _repository.GetByIdAsync(id, ct);
        if (section is null)
            return Result.Failure($"Class section with ID '{id}' was not found.", ErrorCodes.NotFound);

        _repository.SoftDelete(section);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Class section soft-deleted: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result.Success();
    }

    private static ClassSectionDto MapToDto(ClassSection section, string className) => new()
    {
        Id = section.Id,
        ClassId = section.ClassId,
        ClassName = className,
        SectionName = section.SectionName,
        RoomNumber = section.RoomNumber,
        Capacity = section.Capacity
    };

    private static ClassSectionDto MapToDto(ClassSection section, Dictionary<long, string> classMap) =>
        MapToDto(section, classMap.TryGetValue(section.ClassId, out var name) ? name : string.Empty);
}
