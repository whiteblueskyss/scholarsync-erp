using FluentValidation;
using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.Admissions;
using ScholarSync.Domain.Entities;
using ScholarSync.Domain.Enums;

namespace ScholarSync.Application.Services;

public class AdmissionApplicationService : IAdmissionApplicationService
{
    private readonly IGenericRepository<AdmissionApplication> _repository;
    private readonly IGenericRepository<AdmissionDocument> _documentRepository;
    private readonly IGenericRepository<User> _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateAdmissionApplicationDto> _createValidator;
    private readonly IValidator<UpdateAdmissionStatusDto> _statusValidator;
    private readonly ILogger<AdmissionApplicationService> _logger;

    public AdmissionApplicationService(
        IGenericRepository<AdmissionApplication> repository,
        IGenericRepository<AdmissionDocument> documentRepository,
        IGenericRepository<User> userRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser,
        IValidator<CreateAdmissionApplicationDto> createValidator,
        IValidator<UpdateAdmissionStatusDto> statusValidator,
        ILogger<AdmissionApplicationService> logger)
    {
        _repository = repository;
        _documentRepository = documentRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _statusValidator = statusValidator;
        _logger = logger;
    }

    public async Task<Result<PagedResult<AdmissionApplicationDto>>> GetAllAsync(
        AdmissionApplicationFilterDto filter, CancellationToken ct = default)
    {
        var all = await _repository.GetAllAsync(ct);
        var query = all.AsQueryable();

        if (filter.Status.HasValue)
            query = query.Where(a => a.Status == filter.Status.Value);

        if (filter.AppliedClass.HasValue)
            query = query.Where(a => a.AppliedClass == filter.AppliedClass.Value);

        if (filter.From.HasValue)
            query = query.Where(a => a.ApplicationDate >= filter.From.Value);

        if (filter.To.HasValue)
            query = query.Where(a => a.ApplicationDate <= filter.To.Value);

        var ordered = query
            .OrderByDescending(a => a.ApplicationDate)
            .ThenByDescending(a => a.CreatedAt)
            .ToList();

        var totalCount = ordered.Count;
        var items = ordered
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        var reviewerIds = items
            .Where(a => a.ReviewedByUserId.HasValue)
            .Select(a => a.ReviewedByUserId!.Value)
            .Distinct()
            .ToList();

        var reviewerMap = new Dictionary<long, string>();
        foreach (var uid in reviewerIds)
        {
            var user = await _userRepository.GetByIdAsync(uid, ct);
            if (user is not null)
                reviewerMap[uid] = user.Username;
        }

        var applicationIds = items.Select(a => a.Id).ToList();
        var allDocs = await _documentRepository.FindAsync(d => applicationIds.Contains(d.AdmissionApplicationId), ct);
        var docsGrouped = allDocs.GroupBy(d => d.AdmissionApplicationId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var dtos = items.Select(a =>
        {
            docsGrouped.TryGetValue(a.Id, out var docs);
            reviewerMap.TryGetValue(a.ReviewedByUserId ?? 0, out var reviewerUsername);
            return MapToDto(a, reviewerUsername, docs ?? []);
        }).ToList();

        var paged = PagedResult<AdmissionApplicationDto>.Create(dtos, totalCount, filter.PageNumber, filter.PageSize);
        return Result<PagedResult<AdmissionApplicationDto>>.Success(paged);
    }

    public async Task<Result<AdmissionApplicationDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var application = await _repository.GetByIdAsync(id, ct);
        if (application is null)
            return Result<AdmissionApplicationDto>.Failure(
                $"Admission application with ID '{id}' was not found.", ErrorCodes.NotFound);

        var docs = await _documentRepository.FindAsync(d => d.AdmissionApplicationId == id, ct);

        string? reviewerUsername = null;
        if (application.ReviewedByUserId.HasValue)
        {
            var reviewer = await _userRepository.GetByIdAsync(application.ReviewedByUserId.Value, ct);
            reviewerUsername = reviewer?.Username;
        }

        return Result<AdmissionApplicationDto>.Success(MapToDto(application, reviewerUsername, docs.ToList()));
    }

    public async Task<Result<AdmissionApplicationDto>> GetByApplicationNumberAsync(
        string applicationNumber, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(applicationNumber))
            return Result<AdmissionApplicationDto>.Failure(
                "Application number is required.", ErrorCodes.ValidationFailed);

        var application = await _repository.FirstOrDefaultAsync(
            a => a.ApplicationNumber == applicationNumber.Trim(), ct);

        if (application is null)
            return Result<AdmissionApplicationDto>.Failure(
                $"Admission application with number '{applicationNumber}' was not found.", ErrorCodes.NotFound);

        var docs = await _documentRepository.FindAsync(
            d => d.AdmissionApplicationId == application.Id, ct);

        string? reviewerUsername = null;
        if (application.ReviewedByUserId.HasValue)
        {
            var reviewer = await _userRepository.GetByIdAsync(application.ReviewedByUserId.Value, ct);
            reviewerUsername = reviewer?.Username;
        }

        return Result<AdmissionApplicationDto>.Success(MapToDto(application, reviewerUsername, docs.ToList()));
    }

    public async Task<Result<AdmissionApplicationDto>> CreateAsync(
        CreateAdmissionApplicationDto dto, CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<AdmissionApplicationDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var emailExists = await _repository.AnyAsync(
            a => a.Email == dto.Email.Trim(), ct);
        if (emailExists)
            return Result<AdmissionApplicationDto>.Failure(
                "An admission application with this email already exists.", ErrorCodes.Conflict);

        var applicationNumber = await GenerateApplicationNumberAsync(ct);

        var application = new AdmissionApplication
        {
            ApplicationNumber = applicationNumber,
            ApplicantName = dto.ApplicantName.Trim(),
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
            FatherName = dto.FatherName.Trim(),
            MotherName = dto.MotherName.Trim(),
            GuardianPhone = dto.GuardianPhone.Trim(),
            Email = dto.Email.Trim(),
            PresentAddress = dto.PresentAddress.Trim(),
            PermanentAddress = dto.PermanentAddress.Trim(),
            AppliedClass = dto.AppliedClass,
            PreviousSchool = dto.PreviousSchool?.Trim(),
            PreviousGPA = dto.PreviousGPA,
            Status = AdmissionStatus.Pending,
            ApplicationDate = DateOnly.FromDateTime(DateTime.UtcNow)
        };

        await _repository.AddAsync(application, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Admission application created: {ApplicationNumber} for {ApplicantName}",
            applicationNumber, application.ApplicantName);

        return Result<AdmissionApplicationDto>.Success(MapToDto(application, null, []));
    }

    public async Task<Result<AdmissionApplicationDto>> UpdateStatusAsync(
        long id, UpdateAdmissionStatusDto dto, CancellationToken ct = default)
    {
        var validation = await _statusValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<AdmissionApplicationDto>.Failure(
                string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)),
                ErrorCodes.ValidationFailed);

        var application = await _repository.GetByIdAsync(id, ct);
        if (application is null)
            return Result<AdmissionApplicationDto>.Failure(
                $"Admission application with ID '{id}' was not found.", ErrorCodes.NotFound);

        application.Status = dto.Status;
        application.ReviewRemarks = dto.ReviewRemarks?.Trim();
        application.ReviewedByUserId = _currentUser.UserId;
        application.ReviewDate = DateTime.UtcNow;

        _repository.Update(application);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Admission application status updated: {ApplicationNumber} -> {Status} by user {UserId}",
            application.ApplicationNumber, dto.Status, _currentUser.UserId);

        var docs = await _documentRepository.FindAsync(d => d.AdmissionApplicationId == id, ct);

        string? reviewerUsername = null;
        if (application.ReviewedByUserId.HasValue)
        {
            var reviewer = await _userRepository.GetByIdAsync(application.ReviewedByUserId.Value, ct);
            reviewerUsername = reviewer?.Username;
        }

        return Result<AdmissionApplicationDto>.Success(MapToDto(application, reviewerUsername, docs.ToList()));
    }

    public async Task<Result> DeleteAsync(long id, CancellationToken ct = default)
    {
        var application = await _repository.GetByIdAsync(id, ct);
        if (application is null)
            return Result.Failure(
                $"Admission application with ID '{id}' was not found.", ErrorCodes.NotFound);

        if (application.Status == AdmissionStatus.Approved)
            return Result.Failure(
                "Cannot delete an approved admission application.", ErrorCodes.Conflict);

        _repository.SoftDelete(application);
        await _unitOfWork.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Admission application soft-deleted: {ApplicationNumber} by user {UserId}",
            application.ApplicationNumber, _currentUser.UserId);

        return Result.Success();
    }

    private async Task<string> GenerateApplicationNumberAsync(CancellationToken ct)
    {
        var year = DateTime.UtcNow.Year;
        var count = await _repository.CountAsync(
            a => a.ApplicationNumber.StartsWith($"ADM-{year}-"), ct);
        return $"ADM-{year}-{(count + 1):D5}";
    }

    private static AdmissionApplicationDto MapToDto(
        AdmissionApplication application,
        string? reviewerUsername,
        List<AdmissionDocument> documents) => new()
    {
        Id = application.Id,
        ApplicationNumber = application.ApplicationNumber,
        ApplicantName = application.ApplicantName,
        DateOfBirth = application.DateOfBirth,
        Gender = application.Gender,
        FatherName = application.FatherName,
        MotherName = application.MotherName,
        GuardianPhone = application.GuardianPhone,
        Email = application.Email,
        PresentAddress = application.PresentAddress,
        PermanentAddress = application.PermanentAddress,
        AppliedClass = application.AppliedClass,
        PreviousSchool = application.PreviousSchool,
        PreviousGPA = application.PreviousGPA,
        Status = application.Status,
        ApplicationDate = application.ApplicationDate,
        ReviewDate = application.ReviewDate,
        ReviewRemarks = application.ReviewRemarks,
        ReviewedByUserId = application.ReviewedByUserId,
        ReviewedByUsername = reviewerUsername,
        CreatedAt = application.CreatedAt,
        Documents = documents.Select(MapDocumentToDto).ToList()
    };

    private static AdmissionDocumentDto MapDocumentToDto(AdmissionDocument doc) => new()
    {
        Id = doc.Id,
        AdmissionApplicationId = doc.AdmissionApplicationId,
        DocumentName = doc.DocumentName,
        DocumentUrl = doc.DocumentUrl,
        UploadedAt = doc.UploadedAt
    };
}
