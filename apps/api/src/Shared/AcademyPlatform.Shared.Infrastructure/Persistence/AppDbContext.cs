using System.Linq.Expressions;
using AcademyPlatform.Shared.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Options;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

/// <summary>Contexto único de la API. Cada módulo aporta su configuración de entidades (ver <see cref="ModelConfigurationOptions"/>).</summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options, IOptions<ModelConfigurationOptions> modelOptions, ITenantContext tenantContext)
    : DbContext(options)
{
    /// <summary>Nombre del filtro global de academia (B4). Nunca se desactiva.</summary>
    public const string TenantFilter = "Tenant";

    /// <summary>Nombre del filtro global de borrado lógico (<see cref="ISoftDeletable"/>). Es el único que se puede desactivar.</summary>
    public const string SoftDeleteFilter = "SoftDelete";

    /// <summary>Academia de la petición; sin academia el filtro no devuelve filas.</summary>

    internal Guid? CurrentTenantId => tenantContext.TenantId;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.ApplyConfiguration(new AuditLogConfiguration());
        foreach (var assembly in modelOptions.Value.Assemblies)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
        }

        modelBuilder.ApplyUpperSnakeEnums();
        ApplyTenantFilter(modelBuilder);
        ApplySoftDeleteFilter(modelBuilder);
    }

    private static void ApplySoftDeleteFilter(ModelBuilder modelBuilder)
    {
        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes().Where(t => typeof(ISoftDeletable).IsAssignableFrom(t.ClrType)))
        {
            ParameterExpression entity = Expression.Parameter(entityType.ClrType, "e");
            Expression deletedAt = Expression.Property(entity, nameof(ISoftDeletable.DeletedAt));
            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(
                SoftDeleteFilter, Expression.Lambda(Expression.Equal(deletedAt, Expression.Constant(null, typeof(DateTimeOffset?))), entity));
        }
    }

    private void ApplyTenantFilter(ModelBuilder modelBuilder)
    {
        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes().Where(t => typeof(ITenantEntity).IsAssignableFrom(t.ClrType)))
        {
            ParameterExpression entity = Expression.Parameter(entityType.ClrType, "e");
            Expression tenantId = Expression.Convert(Expression.Property(entity, nameof(ITenantEntity.TenantId)), typeof(Guid?));
            Expression current = Expression.Property(Expression.Constant(this), nameof(CurrentTenantId));
            var builder = modelBuilder.Entity(entityType.ClrType);
            builder.HasQueryFilter(TenantFilter, Expression.Lambda(Expression.Equal(tenantId, current), entity));

            // UPDATE/DELETE llevan "AND tenant_id = @original": si la fila es de otra academia afectan 0 filas y EF lanza
            // DbUpdateConcurrencyException (cubre Update/Attach/Remove de entidades armadas a mano con el Id de otra academia).
            builder.Property(nameof(ITenantEntity.TenantId)).IsConcurrencyToken();
        }
    }
}
