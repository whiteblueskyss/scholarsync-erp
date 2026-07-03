using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.Subjects;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class SubjectService : ISubjectService
{
    private readonly IGenericRepository<Subject> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<SubjectService> _logger;

    public SubjectService(
        IGenericRepository<Subject> repository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        ILogger<SubjectService> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<IEnumerable<SubjectDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var subjects = await _repository.GetAllAsync(ct);
        return Result<IEnumerable<SubjectDto>>.Success(subjects.Select(MapToDto));
    }

    public async Task<Result<SubjectDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var subject = await _repository.GetByIdAsync(id, ct);
        if (subject is null)
            return Result<SubjectDto>.Failure($"Subject with ID '{id}' was not found.", ErrorCodes.NotFound);

        return Result<SubjectDto>.Success(MapToDto(subject));
    }

    public async Task<Result<SubjectDto>> CreateAsync(CreateSubjectDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result<SubjectDto>.Failure("Subject name is required.", ErrorCodes.ValidationFailed);

        var nameExists = await _repository.AnyAsync(x => x.Name == dto.Name.Trim(), ct);
        if (nameExists)
            return Result<SubjectDto>.Failure($"A subject with name '{dto.Name}' already exists.", ErrorCodes.Conflict);

        if (!string.IsNullOrWhiteSpace(dto.Code))
        {
            var codeExists = await _repository.AnyAsync(x => x.Code == dto.Code.Trim(), ct);
            if (codeExists)
                return Result<SubjectDto>.Failure($"A subject with code '{dto.Code}' already exists.", ErrorCodes.Conflict);
        }

        var subject = new Subject
        {
            Name = dto.Name.Trim(),
            Code = dto.Code?.Trim() ?? string.Empty,
            Description = dto.Description?.Trim(),
            IsElective = dto.IsElective
        };

        await _repository.AddAsync(subject, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Subject created: {Name} by user {UserId}", subject.Name, _currentUser.UserId);

        return Result<SubjectDto>.Success(MapToDto(subject));
    }

    public async Task<Result<SubjectDto>> UpdateAsync(long id, UpdateSubjectDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result<SubjectDto>.Failure("Subject name is required.", ErrorCodes.ValidationFailed);

        var subject = await _repository.GetByIdAsync(id, ct);
        if (subject is null)
            return Result<SubjectDto>.Failure($"Subject with ID '{id}' was not found.", ErrorCodes.NotFound);

        var nameConflict = await _repository.AnyAsync(x => x.Name == dto.Name.Trim() && x.Id != id, ct);
        if (nameConflict)
            return Result<SubjectDto>.Failure($"A subject with name '{dto.Name}' already exists.", ErrorCodes.Conflict);

        if (!string.IsNullOrWhiteSpace(dto.Code))
        {
            var codeConflict = await _repository.AnyAsync(x => x.Code == dto.Code.Trim() && x.Id != id, ct);
            if (codeConflict)
                return Result<SubjectDto>.Failure($"A subject with code '{dto.Code}' already exists.", ErrorCodes.Conflict);
        }

        subject.Name = dto.Name.Trim();
        subject.Code = dto.Code?.Trim() ?? string.Empty;
        subject.Description = dto.Description?.Trim();
        subject.IsElective = dto.IsElective;

        _repository.Update(subject);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Subject updated: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result<SubjectDto>.Success(MapToDto(subject));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var subject = await _repository.GetByIdAsync(id, ct);
        if (subject is null)
            return Result.Failure($"Subject with ID '{id}' was not found.", ErrorCodes.NotFound);

        _repository.SoftDelete(subject);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Subject soft-deleted: {Id} by user {UserId}", id, _currentUser.UserId);

        return Result.Success();
    }

    private static SubjectDto MapToDto(Subject subject) => new()
    {
        Id = subject.Id,
        Name = subject.Name,
        Code = string.IsNullOrEmpty(subject.Code) ? null : subject.Code,
        Description = subject.Description,
        IsElective = subject.IsElective
    };
}
