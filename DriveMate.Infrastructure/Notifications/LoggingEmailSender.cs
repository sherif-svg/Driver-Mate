using DriveMate.Application.Interfaces.Notifications;
using Microsoft.Extensions.Logging;

namespace DriveMate.Infrastructure.Notifications;

public class LoggingEmailSender : IEmailSender
{
    private readonly ILogger<LoggingEmailSender> _logger;

    public LoggingEmailSender(ILogger<LoggingEmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("EMAIL to={ToEmail} subject={Subject}\n{Body}", toEmail, subject, body);
        return Task.CompletedTask;
    }
}

