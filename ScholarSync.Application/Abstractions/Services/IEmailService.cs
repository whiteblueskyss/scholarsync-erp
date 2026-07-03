namespace ScholarSync.Application.Abstractions.Services;

public interface IEmailService
{
    Task<bool> SendAsync(string to, string subject, string body, bool isHtml = false, CancellationToken ct = default);
    Task<bool> SendBulkAsync(IEnumerable<string> recipients, string subject, string body, bool isHtml = false, CancellationToken ct = default);
}
