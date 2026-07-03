namespace ScholarSync.Application.Abstractions.Services;

public interface ISmsService
{
    Task<bool> SendAsync(string phoneNumber, string message, CancellationToken ct = default);
    Task<bool> SendBulkAsync(IEnumerable<string> phoneNumbers, string message, CancellationToken ct = default);
}
