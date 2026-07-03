using ScholarSync.Application.Common;
using ScholarSync.Application.DTOs.Auth;

namespace ScholarSync.Application.Abstractions.Services;

public interface IAuthService
{
    Task<Result<TokenResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<Result<TokenResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
}
