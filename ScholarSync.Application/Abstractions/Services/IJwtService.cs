namespace ScholarSync.Application.Abstractions.Services;

public interface IJwtService
{
    string GenerateToken(long userId, string username, string role);
    DateTime GetExpiry();
}
