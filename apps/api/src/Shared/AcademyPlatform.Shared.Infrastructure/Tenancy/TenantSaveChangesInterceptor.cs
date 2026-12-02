using AcademyPlatform.Shared.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AcademyPlatform.Shared.Infrastructure.Tenancy;

/// <summary>Barrera B4: asigna <c>TenantId</c> al crear y prohíbe cambiarlo al modificar. El código de las features nunca lo asigna.</summary>
public sealed class TenantSaveChangesInterceptor(ITenantContext tenantContext) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ArgumentNullException.ThrowIfNull(eventData);
        Apply(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventData);
        Apply(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void Apply(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (EntityEntry<ITenantEntity> entry in context.ChangeTracker.Entries<ITenantEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.TenantId = tenantContext.TenantId
                        ?? throw new InvalidOperationException("No hay academia en el contexto: no se puede crear un registro de academia.");
                    break;
                case EntityState.Modified:
                    PropertyEntry<ITenantEntity, Guid> tenant = entry.Property(e => e.TenantId);
                    if (tenant.IsModified && tenant.OriginalValue != tenant.CurrentValue)
                    {
                        throw new InvalidOperationException("TenantId no puede cambiar.");
                    }

                    break;
            }
        }
    }
}
