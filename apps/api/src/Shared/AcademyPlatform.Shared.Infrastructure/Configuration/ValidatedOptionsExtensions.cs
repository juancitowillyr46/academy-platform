using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AcademyPlatform.Shared.Infrastructure.Configuration;

public static class ValidatedOptionsExtensions
{
    /// <summary>Vincula una sección de configuración y la valida al arrancar; el error nombra la sección y la propiedad.</summary>
    public static IServiceCollection AddValidatedOptions<TOptions>(this IServiceCollection services, string section)
        where TOptions : class
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(section);

        services.AddOptions<TOptions>().BindConfiguration(section).ValidateOnStart();
        services.AddSingleton<IValidateOptions<TOptions>>(new SectionValidator<TOptions>(section));
        return services;
    }

    private sealed class SectionValidator<TOptions>(string section) : IValidateOptions<TOptions>
        where TOptions : class
    {
        public ValidateOptionsResult Validate(string? name, TOptions options)
        {
            var results = new List<ValidationResult>();
            if (Validator.TryValidateObject(options, new ValidationContext(options), results, validateAllProperties: true))
            {
                return ValidateOptionsResult.Success;
            }

            IEnumerable<string> failures = results.Select(r =>
                $"Configuración '{section}' inválida: {string.Join(", ", r.MemberNames)}: {r.ErrorMessage}");
            return ValidateOptionsResult.Fail(failures);
        }
    }
}
