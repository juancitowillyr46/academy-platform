using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

/// <summary>Ensamblados de módulos cuyas <c>IEntityTypeConfiguration</c> aplica <see cref="AppDbContext"/>.</summary>
public sealed class ModelConfigurationOptions
{
    public IList<Assembly> Assemblies { get; } = [];
}

public static class ModelConfigurationExtensions
{
    /// <summary>Un módulo registra aquí el ensamblado donde viven las configuraciones de sus entidades.</summary>
    public static IServiceCollection AddModelConfigurations(this IServiceCollection services, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services.Configure<ModelConfigurationOptions>(o => o.Assemblies.Add(assembly));
    }
}
