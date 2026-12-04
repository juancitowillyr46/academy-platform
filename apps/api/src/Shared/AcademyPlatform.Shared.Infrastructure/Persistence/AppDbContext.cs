using System.Linq.Expressions;
using AcademyPlatform.Shared.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Options;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

/// <summary>The API's only context. Each module contributes its entity configuration (see <see cref="ModelConfigurationOptions"/>).</summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options, IOptions<ModelConfigurationOptions> modelOptions, ITenantContext tenantContext)
    : DbContext(options)
{
    /// <summary>Name of the global academy filter (B4). Never disabled.</summary>
    public const string TenantFilter = "Tenant";

    /// <summary>Name of the global soft-delete filter (<see cref="ISoftDeletable"/>). The only one that may be disabled.</summary>
    public const string SoftDeleteFilter = "SoftDelete";

    /// <summary>Academy of the request; without one the filter returns no rows.</summary>

    internal Guid? CurrentTenantId => tenantContext.TenantId;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.ApplyConfiguration(new AuditLogConfiguration());
        modelBuilder.HasDbFunction(() => SearchText.Normalize(default!)).HasName("normalize_search").HasSchema("public");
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

            // UPDATE/DELETE carry "AND tenant_id = @original": if the row belongs to another academy they affect 0 rows and EF throws
            // DbUpdateConcurrencyException (covers Update/Attach/Remove of hand-built entities with another academy's Id).
            builder.Property(nameof(ITenantEntity.TenantId)).IsConcurrencyToken();
        }
    }
}
