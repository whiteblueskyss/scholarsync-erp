using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using ScholarSync.Application.Abstractions.Services;

namespace ScholarSync.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public long? UserId
    {
        get
        {
            var claim = User?.FindFirst("sub")
                     ?? User?.FindFirst("UserId")
                     ?? User?.FindFirst(ClaimTypes.NameIdentifier);

            if (claim is null)
                return null;

            return long.TryParse(claim.Value, out var id) ? id : null;
        }
    }

    public string? Username =>
        User?.FindFirst("unique_name")?.Value
        ?? User?.FindFirst(ClaimTypes.Name)?.Value;

    public string? Role =>
        User?.FindFirst("role")?.Value
        ?? User?.FindFirst(ClaimTypes.Role)?.Value;

    public bool IsAuthenticated =>
        User?.Identity?.IsAuthenticated ?? false;
}
