using FluentValidation;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.Notices;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class NoticeService : INoticeService
{
    private readonly IGenericRepository<Notice> _noticeRepository;
    private readonly IGenericRepository<User> _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateNoticeDto> _createValidator;
    private readonly IValidator<UpdateNoticeDto> _updateValidator;
    private readonly ILogger<NoticeService> _logger;

    public NoticeService(
        IGenericRepository<Notice> noticeRepository,
        IGenericRepository<User> userRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateNoticeDto> createValidator,
        IValidator<UpdateNoticeDto> updateValidator,
        ILogger<NoticeService> logger)
    {
        _noticeRepository = noticeRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<Result<PagedResult<NoticeDto>>> GetAllAsync(NoticeFilterDto filter, CancellationToken ct = default)
    {
        var allNotices = await _noticeRepository.GetAllAsync(ct);

        var query = allNotices.AsQueryable();

        if (filter.Target.HasValue)
            query = query.Where(n => n.Target == filter.Target.Value);

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.ToLowerInvariant();
            query = query.Where(n =>
                n.Title.ToLower().Contains(term) ||
                n.Content.ToLower().Contains(term));
        }

        if (filter.IsActive.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            if (filter.IsActive.Value)
                query = query.Where(n =>
                    (!n.PublishedDate.HasValue || n.PublishedDate.Value <= today) &&
                    (!n.ExpiryDate.HasValue || n.ExpiryDate.Value >= today));
            else
                query = query.Where(n =>
                    n.ExpiryDate.HasValue && n.ExpiryDate.Value < today);
        }

        var ordered = query
            .OrderByDescending(n => n.CreatedAt)
            .ToList();

        var totalCount = ordered.Count;
        var items = ordered
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        var userIds = items
            .Where(n => n.CreatedByUserId.HasValue)
            .Select(n => n.CreatedByUserId!.Value)
            .Distinct()
            .ToList();

        var users = new Dictionary<long, string>();
        foreach (var uid in userIds)
        {
            var user = await _userRepository.GetByIdAsync(uid, ct);
            if (user is not null)
                users[uid] = user.Username;
        }

        var dtos = items.Select(n => MapToDto(n, n.CreatedByUserId.HasValue && users.TryGetValue(n.CreatedByUserId.Value, out var u) ? u : null)).ToList();
        var paged = PagedResult<NoticeDto>.Create(dtos, totalCount, filter.PageNumber, filter.PageSize);

        return Result<PagedResult<NoticeDto>>.Success(paged);
    }

    public async Task<Result<NoticeDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var notice = await _noticeRepository.GetByIdAsync(id, ct);
        if (notice is null)
            return Result<NoticeDto>.Failure($"Notice with ID '{id}' was not found.", ErrorCodes.NotFound);

        string? username = null;
        if (notice.CreatedByUserId.HasValue)
        {
            var user = await _userRepository.GetByIdAsync(notice.CreatedByUserId.Value, ct);
            username = user?.Username;
        }

        return Result<NoticeDto>.Success(MapToDto(notice, username));
    }

    public async Task<Result<PagedResult<NoticeDto>>> GetActiveAsync(NoticeFilterDto filter, CancellationToken ct = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var allNotices = await _noticeRepository.FindAsync(n =>
            (!n.PublishedDate.HasValue || n.PublishedDate.Value <= today) &&
            (!n.ExpiryDate.HasValue || n.ExpiryDate.Value >= today), ct);

        var query = allNotices.AsQueryable();

        if (filter.Target.HasValue)
            query = query.Where(n => n.Target == filter.Target.Value);

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.ToLowerInvariant();
            query = query.Where(n =>
                n.Title.ToLower().Contains(term) ||
                n.Content.ToLower().Contains(term));
        }

        var ordered = query
            .OrderByDescending(n => n.CreatedAt)
            .ToList();

        var totalCount = ordered.Count;
        var items = ordered
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        var userIds = items
            .Where(n => n.CreatedByUserId.HasValue)
            .Select(n => n.CreatedByUserId!.Value)
            .Distinct()
            .ToList();

        var users = new Dictionary<long, string>();
        foreach (var uid in userIds)
        {
            var user = await _userRepository.GetByIdAsync(uid, ct);
            if (user is not null)
                users[uid] = user.Username;
        }

        var dtos = items.Select(n => MapToDto(n, n.CreatedByUserId.HasValue && users.TryGetValue(n.CreatedByUserId.Value, out var u) ? u : null)).ToList();
        var paged = PagedResult<NoticeDto>.Create(dtos, totalCount, filter.PageNumber, filter.PageSize);

        return Result<PagedResult<NoticeDto>>.Success(paged);
    }

    public async Task<Result<NoticeDto>> CreateAsync(CreateNoticeDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<NoticeDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var notice = new Notice
        {
            Title = dto.Title,
            Content = dto.Content,
            PublishedDate = dto.PublishedDate,
            ExpiryDate = dto.ExpiryDate,
            Target = dto.Target,
            AttachmentUrl = dto.AttachmentUrl,
            CreatedByUserId = _currentUser.UserId
        };

        await _noticeRepository.AddAsync(notice, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Notice created: '{Title}' by user {UserId}", dto.Title, _currentUser.UserId);

        string? username = null;
        if (notice.CreatedByUserId.HasValue)
        {
            var user = await _userRepository.GetByIdAsync(notice.CreatedByUserId.Value, ct);
            username = user?.Username;
        }

        return Result<NoticeDto>.Success(MapToDto(notice, username));
    }

    public async Task<Result<NoticeDto>> UpdateAsync(long id, UpdateNoticeDto dto, CancellationToken ct = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<NoticeDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var notice = await _noticeRepository.GetByIdAsync(id, ct);
        if (notice is null)
            return Result<NoticeDto>.Failure($"Notice with ID '{id}' was not found.", ErrorCodes.NotFound);

        notice.Title = dto.Title;
        notice.Content = dto.Content;
        notice.ExpiryDate = dto.ExpiryDate;
        notice.Target = dto.Target;
        notice.AttachmentUrl = dto.AttachmentUrl;

        _noticeRepository.Update(notice);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Notice updated: ID {NoticeId}", id);

        string? username = null;
        if (notice.CreatedByUserId.HasValue)
        {
            var user = await _userRepository.GetByIdAsync(notice.CreatedByUserId.Value, ct);
            username = user?.Username;
        }

        return Result<NoticeDto>.Success(MapToDto(notice, username));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var notice = await _noticeRepository.GetByIdAsync(id, ct);
        if (notice is null)
            return Result.Failure($"Notice with ID '{id}' was not found.", ErrorCodes.NotFound);

        _noticeRepository.SoftDelete(notice);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation("Notice soft-deleted: ID {NoticeId}", id);

        return Result.Success();
    }

    private static NoticeDto MapToDto(Notice notice, string? createdByUsername) => new()
    {
        Id = notice.Id,
        Title = notice.Title,
        Content = notice.Content,
        PublishedDate = notice.PublishedDate,
        ExpiryDate = notice.ExpiryDate,
        Target = notice.Target,
        AttachmentUrl = notice.AttachmentUrl,
        CreatedByUsername = createdByUsername,
        CreatedAt = notice.CreatedAt
    };
}
