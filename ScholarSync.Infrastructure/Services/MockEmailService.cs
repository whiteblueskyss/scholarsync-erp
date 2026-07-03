using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Services;

namespace ScholarSync.Infrastructure.Services;

public class MockEmailService : IEmailService
{
    private readonly ILogger<MockEmailService> _logger;

    public MockEmailService(ILogger<MockEmailService> logger)
    {
        _logger = logger;
    }

    public Task<bool> SendAsync(string to, string subject, string body, bool isHtml = false, CancellationToken ct = default)
    {
        _logger.LogInformation("[EMAIL] To: {To} | Subject: {Subject} | Body: {Body}", to, subject, body);
        return Task.FromResult(true);
    }

    public Task<bool> SendBulkAsync(IEnumerable<string> recipients, string subject, string body, bool isHtml = false, CancellationToken ct = default)
    {
        foreach (var recipient in recipients)
            _logger.LogInformation("[EMAIL-BULK] To: {To} | Subject: {Subject}", recipient, subject);

        return Task.FromResult(true);
    }
}
