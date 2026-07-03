using Microsoft.Extensions.Logging;
using ScholarSync.Application.Abstractions.Services;

namespace ScholarSync.Infrastructure.Services;

public class MockSmsService : ISmsService
{
    private readonly ILogger<MockSmsService> _logger;

    public MockSmsService(ILogger<MockSmsService> logger)
    {
        _logger = logger;
    }

    public Task<bool> SendAsync(string phoneNumber, string message, CancellationToken ct = default)
    {
        _logger.LogInformation("[SMS] To: {PhoneNumber} | Message: {Message}", phoneNumber, message);
        return Task.FromResult(true);
    }

    public Task<bool> SendBulkAsync(IEnumerable<string> phoneNumbers, string message, CancellationToken ct = default)
    {
        foreach (var phone in phoneNumbers)
            _logger.LogInformation("[SMS-BULK] To: {PhoneNumber} | Message: {Message}", phone, message);

        return Task.FromResult(true);
    }
}
