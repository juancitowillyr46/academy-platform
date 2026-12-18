using AcademyPlatform.Shared.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AcademyPlatform.Shared.Infrastructure.Tenancy;

/// <summary>Barrier B4: assigns <c>TenantId</c> on create; on change or delete it requires the academy of the request and forbids changing it. Feature code never assigns it.</summary>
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
                    AssignRequestTenant(entry);
                    break;
                case EntityState.Modified or EntityState.Deleted:
                    RejectRowOfAnotherTenantOrMovedToAnother(entry);
                    break;
            }
        }
    }

    private void AssignRequestTenant(EntityEntry<ITenantEntity> entry) =>
        entry.Entity.TenantId = tenantContext.TenantId
            ?? throw new InvalidOperationException("There is no academy in the context: an academy record cannot be created.");

    private void RejectRowOfAnotherTenantOrMovedToAnother(EntityEntry<ITenantEntity> entry)
    {
        Guid requestTenant = tenantContext.TenantId
            ?? throw new InvalidOperationException("There is no academy in the context: an academy record cannot be changed.");
        PropertyEntry<ITenantEntity, Guid> rowTenant = entry.Property(e => e.TenantId);
        bool belongsToAnother = rowTenant.OriginalValue != requestTenant;
        bool movedToAnother = rowTenant.CurrentValue != rowTenant.OriginalValue;
        if (belongsToAnother || movedToAnother)
        {
            throw new InvalidOperationException("The record does not belong to the academy of the request, or its TenantId changed.");
        }
    }
}
