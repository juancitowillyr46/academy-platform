using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

/// <summary>Module assemblies whose <c>IEntityTypeConfiguration</c> is applied by <see cref="AppDbContext"/>.</summary>
public sealed class ModelConfigurationOptions
{
    public IList<Assembly> Assemblies { get; } = [];
}

public static class ModelConfigurationExtensions
{
    /// <summary>A module registers here the assembly that holds its entity configurations.</summary>
    public static IServiceCollection AddModelConfigurations(this IServiceCollection services, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services.Configure<ModelConfigurationOptions>(o => o.Assemblies.Add(assembly));
    }
}
