using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

/// <summary>Contexto único de la API. Cada módulo aporta su configuración de entidades (ver <see cref="ModelConfigurationOptions"/>).</summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options, IOptions<ModelConfigurationOptions> modelOptions)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var assembly in modelOptions.Value.Assemblies)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
        }

        modelBuilder.ApplyUpperSnakeEnums();
    }
}
