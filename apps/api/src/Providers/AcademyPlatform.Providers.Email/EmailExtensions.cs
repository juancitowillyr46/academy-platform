using AcademyPlatform.Shared.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Providers.Email;

public static class EmailExtensions
{
    public static IServiceCollection AddEmail(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddOptions<EmailOptions>()
            .BindConfiguration(EmailOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        return services.AddSingleton<IEmailSender, SmtpEmailSender>();
    }
}
