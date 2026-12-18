using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

public sealed class ModelConfigurationOptions
{
    public IList<Assembly> Assemblies { get; } = [];
}

public static class ModelConfigurationExtensions
{
    public static IServiceCollection AddModelConfigurations(this IServiceCollection services, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services.Configure<ModelConfigurationOptions>(o => o.Assemblies.Add(assembly));
    }
}
