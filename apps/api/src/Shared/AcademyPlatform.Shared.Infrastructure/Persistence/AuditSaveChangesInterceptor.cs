using System.Diagnostics;
using System.Text.Json;
using AcademyPlatform.Shared.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

/// <summary>
/// Audit (ADR 0023): fills <c>created_*</c>/<c>updated_*</c> of <see cref="IAuditable"/> entities, turns <c>Remove()</c> into
/// <c>deleted_at</c>/<c>deleted_by</c> for <see cref="ISoftDeletable"/> and writes to <c>audit_logs</c> every create, change and delete on the academy's
/// tables (<see cref="ITenantEntity"/>) and of the academy itself (<c>tenants</c>, HU-01.10), in the same transaction. Without a user (worker) the <c>*_by</c> fields stay empty and the actor is <c>SYSTEM</c>.
/// Must be registered AFTER the tenant interceptor: the <c>audit_logs</c> row takes the already validated <c>TenantId</c> of the audited row (never of the request).
/// </summary>
public sealed class AuditSaveChangesInterceptor(ICurrentUser currentUser) : SaveChangesInterceptor
{
    private const string Redacted = "[REDACTED]";

    // The academy's own row: its audit_logs row belongs to the academy it describes (HU-01.10). Named by table because
    // Shared.Infrastructure does not see the Tenancy module; it cannot be an ITenantEntity (no TenantId, no tenant filter).
    private const string TenantsTable = "tenants";

    private static readonly HashSet<string> AuditColumns = new(StringComparer.Ordinal)
    {
        "CreatedAt", "CreatedBy", "UpdatedAt", "UpdatedBy", nameof(ISoftDeletable.DeletedAt), nameof(ISoftDeletable.DeletedBy),
    };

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

        DateTimeOffset now = DateTimeOffset.UtcNow;
        Guid? user = currentUser.UserId;
        var logs = new List<AuditLog>();
        foreach (EntityEntry entry in context.ChangeTracker.Entries().Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted).ToList())
        {
            if (entry.Entity is AuditLog)
            {
                if (entry.State is EntityState.Modified or EntityState.Deleted)
                {
                    throw new InvalidOperationException("audit_logs is immutable: an AuditLog row is never changed or deleted.");
                }

                continue;
            }

            AuditAction? action = ActionOf(entry);
            string? changes = ChangesOf(entry, action);
            if (TenantOf(entry) is { } tenantId && action is { } audited && (changes is not null || audited != AuditAction.Update))
            {
                logs.Add(new AuditLog
                {
                    Id = Guid.CreateVersion7(),
                    TenantId = tenantId,
                    UserId = user,
                    ActorType = user is null ? AuditActorType.System : AuditActorType.User,
                    Action = audited,
                    Entity = entry.Metadata.GetTableName() ?? entry.Metadata.ClrType.Name,
                    EntityId = EntityIdOf(entry),
                    Changes = changes,
                    RequestId = Activity.Current?.Id,
                    CreatedAt = now,
                });
            }

            Stamp(entry, now, user);
        }

        context.Set<AuditLog>().AddRange(logs);
    }

    private static Guid? TenantOf(EntityEntry entry) => entry.Entity switch
    {
        ITenantEntity tenantEntity => tenantEntity.TenantId,
        _ when entry.Metadata.GetTableName() == TenantsTable => EntityIdOf(entry),
        _ => null,
    };

    private static AuditAction? ActionOf(EntityEntry entry)
    {
        switch (entry.State)
        {
            case EntityState.Added:
                return AuditAction.Create;
            case EntityState.Deleted:
                return AuditAction.Delete;
            default:
                if (entry.Entity is ISoftDeletable)
                {
                    object? before = entry.Property(nameof(ISoftDeletable.DeletedAt)).OriginalValue;
                    object? after = entry.Property(nameof(ISoftDeletable.DeletedAt)).CurrentValue;
                    if (before is null && after is not null)
                    {
                        return AuditAction.Delete;
                    }

                    if (before is not null && after is null)
                    {
                        return AuditAction.Restore;
                    }
                }

                return AuditAction.Update;
        }
    }

    /// <summary>Before/after by column name, without the audit columns (already in the <c>audit_logs</c> row).</summary>
    private static string? ChangesOf(EntityEntry entry, AuditAction? action)
    {
        var before = new SortedDictionary<string, object?>(StringComparer.Ordinal);
        var after = new SortedDictionary<string, object?>(StringComparer.Ordinal);
        foreach (PropertyEntry property in entry.Properties.Where(p => !AuditColumns.Contains(p.Metadata.Name)))
        {
            string column = property.Metadata.GetColumnName();
            switch (entry.State)
            {
                case EntityState.Added:
                    after[column] = Value(property, original: false);
                    break;
                case EntityState.Deleted:
                    before[column] = Value(property, original: true);
                    break;
                default:
                    if (property.IsModified && !property.Metadata.IsPrimaryKey())
                    {
                        before[column] = Value(property, original: true);
                        after[column] = Value(property, original: false);
                    }

                    break;
            }
        }

        if (action == AuditAction.Delete && entry.State == EntityState.Modified)
        {
            // Soft delete: "before" is the row as it was; there is no "after".
            before.Clear();
            after.Clear();
            foreach (PropertyEntry property in entry.Properties.Where(p => !AuditColumns.Contains(p.Metadata.Name)))
            {
                before[property.Metadata.GetColumnName()] = Value(property, original: true);
            }
        }

        if (before.Count == 0 && after.Count == 0)
        {
            return null;
        }

        if (action == AuditAction.Update && entry.Metadata.FindPrimaryKey() is { Properties: { Count: > 1 } keys })
        {
            // A composite key does not fit in entity_id: without it the log does not say which row changed.
            foreach (IProperty key in keys)
            {
                before[key.GetColumnName()] = after[key.GetColumnName()] = Provider(key, entry.Property(key).CurrentValue);
            }
        }

        return JsonSerializer.Serialize(new { before = before.Count == 0 ? null : before, after = after.Count == 0 ? null : after });
    }

    /// <summary>Value for the before/after; columns marked with <see cref="AuditIgnoreAttribute"/> appear by name, never with their value.</summary>
    private static object? Value(PropertyEntry property, bool original)
    {
        if (property.Metadata.PropertyInfo?.IsDefined(typeof(AuditIgnoreAttribute), inherit: true) == true)
        {
            return Redacted;
        }

        return Provider(property.Metadata, original ? property.OriginalValue : property.CurrentValue);
    }

    private static object? Provider(IProperty property, object? value) =>
        value is null ? null : property.GetValueConverter()?.ConvertToProvider(value) ?? value;

    private static Guid? EntityIdOf(EntityEntry entry) =>
        entry.Metadata.FindPrimaryKey() is { Properties: [var key] } && entry.Property(key.Name).CurrentValue is Guid id ? id : null;

    private static void Stamp(EntityEntry entry, DateTimeOffset now, Guid? user)
    {
        if (entry.Entity is ISoftDeletable && entry.State == EntityState.Deleted)
        {
            // Remove() → UPDATE of deleted_at/deleted_by; the rest of the row is untouched.
            entry.State = EntityState.Unchanged;
            entry.Property(nameof(ISoftDeletable.DeletedAt)).CurrentValue = now;
            entry.Property(nameof(ISoftDeletable.DeletedBy)).CurrentValue = user;
        }

        if (entry.Entity is not IAuditable || entry.State is EntityState.Deleted or EntityState.Unchanged)
        {
            return;
        }

        if (entry.State == EntityState.Added)
        {
            entry.Property("CreatedAt").CurrentValue = now;
            entry.Property("CreatedBy").CurrentValue = user;
        }

        entry.Property("UpdatedAt").CurrentValue = now;
        entry.Property("UpdatedBy").CurrentValue = user;
    }
}
