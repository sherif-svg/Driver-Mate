using DriveMate.Application.Interfaces.AI;
using DriveMate.Application.Interfaces.Notifications;
using DriveMate.Application.Interfaces.Security;
using DriveMate.Infrastructure.AI;
using DriveMate.Infrastructure.Notifications;
using DriveMate.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DriveMate.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAudioStorageService, LocalAudioStorageService>();

        var smtpHost = configuration["Smtp:Host"];
        if (!string.IsNullOrWhiteSpace(smtpHost))
        {
            services.AddScoped<IEmailSender, SmtpEmailSender>();
        }
        else
        {
            services.AddScoped<IEmailSender, LoggingEmailSender>();
        }

        services.AddHttpClient<IAiChatService, OpenAiChatService>();

        return services;
    }
}




