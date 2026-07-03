using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Repositories;
using ScholarSync.Application.Abstractions.Services;
using ScholarSync.Application.Common;
using ScholarSync.Application.Common.Errors;
using ScholarSync.Application.DTOs.Auth;
using ScholarSync.Domain.Entities;

namespace ScholarSync.Application.Services;

public class AuthService : IAuthService
{
    private readonly IGenericRepository<User> _userRepository;
    private readonly IGenericRepository<Role> _roleRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IGenericRepository<User> userRepository,
        IGenericRepository<Role> roleRepository,
        IUnitOfWork unitOfWork,
        IJwtService jwtService,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<Result<TokenResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.UsernameOrEmail) || string.IsNullOrWhiteSpace(request.Password))
            return Result<TokenResponse>.Failure("Username/email and password are required.", ErrorCodes.ValidationFailed);

        // Look up by username or email
        var user = await _userRepository.FirstOrDefaultAsync(
            u => u.Username == request.UsernameOrEmail || u.Email == request.UsernameOrEmail,
            ct);

        if (user is null)
            return Result<TokenResponse>.Failure("Invalid credentials.", ErrorCodes.Unauthorized);

        if (!user.IsActive)
            return Result<TokenResponse>.Failure("Account is inactive. Please contact an administrator.", ErrorCodes.Unauthorized);

        bool passwordValid;
        try
        {
            passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "BCrypt verification failed for user {Username}", user.Username);
            return Result<TokenResponse>.Failure("Invalid credentials.", ErrorCodes.Unauthorized);
        }

        if (!passwordValid)
            return Result<TokenResponse>.Failure("Invalid credentials.", ErrorCodes.Unauthorized);

        // Load role for the claim
        var role = await _roleRepository.GetByIdAsync(user.RoleId, ct);
        if (role is null)
        {
            _logger.LogWarning("User {UserId} has RoleId {RoleId} that no longer exists.", user.Id, user.RoleId);
            return Result<TokenResponse>.Failure("User role configuration is invalid.", ErrorCodes.GeneralError);
        }

        // Update last login timestamp
        user.LastLoginAt = DateTime.UtcNow;
        _userRepository.Update(user);

        try
        {
            await _unitOfWork.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update LastLoginAt for user {UserId}", user.Id);
            // Non-fatal — still issue the token
        }

        var token = _jwtService.GenerateToken(user.Id, user.Username, role.Name);
        var expiresAt = _jwtService.GetExpiry();

        return Result<TokenResponse>.Success(new TokenResponse
        {
            Token = token,
            Username = user.Username,
            Role = role.Name,
            ExpiresAt = expiresAt
        });
    }

    public async Task<Result<TokenResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        // Validate required fields
        if (string.IsNullOrWhiteSpace(request.Username))
            return Result<TokenResponse>.Failure("Username is required.", ErrorCodes.ValidationFailed);

        if (string.IsNullOrWhiteSpace(request.Email))
            return Result<TokenResponse>.Failure("Email is required.", ErrorCodes.ValidationFailed);

        if (string.IsNullOrWhiteSpace(request.Password))
            return Result<TokenResponse>.Failure("Password is required.", ErrorCodes.ValidationFailed);

        if (request.RoleId <= 0)
            return Result<TokenResponse>.Failure("A valid RoleId is required.", ErrorCodes.ValidationFailed);

        // Check username uniqueness
        var usernameExists = await _userRepository.AnyAsync(u => u.Username == request.Username, ct);
        if (usernameExists)
            return Result<TokenResponse>.Failure($"Username '{request.Username}' is already taken.", ErrorCodes.Conflict);

        // Check email uniqueness
        var emailExists = await _userRepository.AnyAsync(u => u.Email == request.Email, ct);
        if (emailExists)
            return Result<TokenResponse>.Failure($"Email '{request.Email}' is already registered.", ErrorCodes.Conflict);

        // Validate role exists
        var role = await _roleRepository.GetByIdAsync(request.RoleId, ct);
        if (role is null)
            return Result<TokenResponse>.Failure($"Role with ID {request.RoleId} was not found.", ErrorCodes.NotFound);

        // Hash password
        string passwordHash;
        try
        {
            passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "BCrypt hashing failed during registration for {Username}", request.Username);
            return Result<TokenResponse>.Failure("Failed to process password.", ErrorCodes.GeneralError);
        }

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = passwordHash,
            RoleId = request.RoleId,
            IsActive = true
        };

        await _unitOfWork.BeginTransactionAsync(ct);
        try
        {
            await _userRepository.AddAsync(user, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitTransactionAsync(ct);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(ct);
            _logger.LogError(ex, "Database error while registering user {Username}", request.Username);
            return Result<TokenResponse>.Failure("A database error occurred while creating the account.", ErrorCodes.DatabaseError);
        }

        var token = _jwtService.GenerateToken(user.Id, user.Username, role.Name);
        var expiresAt = _jwtService.GetExpiry();

        return Result<TokenResponse>.Success(new TokenResponse
        {
            Token = token,
            Username = user.Username,
            Role = role.Name,
            ExpiresAt = expiresAt
        });
    }
}
