using System.Diagnostics;
using System.Text.Json;
using AcademyPlatform.Shared.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

/// <summary>
/// Auditoría (ADR 0023): llena <c>created_*</c>/<c>updated_*</c> de las entidades <see cref="IAuditable"/>, convierte <c>Remove()</c> en
/// <c>deleted_at</c>/<c>deleted_by</c> para <see cref="ISoftDeletable"/> y escribe en <c>audit_logs</c> cada alta, cambio y borrado de las tablas
/// de la academia (<see cref="ITenantEntity"/>), en la misma transacción. Sin usuario (worker) los campos <c>*_by</c> quedan vacíos y el actor es <c>SYSTEM</c>.
/// Debe registrarse DESPUÉS del interceptor de tenant: la fila de <c>audit_logs</c> toma el <c>TenantId</c> ya validado de la fila auditada (nunca de la petición).
/// </summary>
public sealed class AuditSaveChangesInterceptor(ICurrentUser currentUser) : SaveChangesInterceptor
{
    private const string Redacted = "[REDACTED]";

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
                    throw new InvalidOperationException("audit_logs es inmutable: una fila AuditLog no se modifica ni se borra.");
                }

                continue;
            }

            AuditAction? action = ActionOf(entry);
            string? changes = ChangesOf(entry, action);
            if (entry.Entity is ITenantEntity && action is { } audited && (changes is not null || audited != AuditAction.Update))
            {
                logs.Add(new AuditLog
                {
                    Id = Guid.CreateVersion7(),
                    TenantId = ((ITenantEntity)entry.Entity).TenantId,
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

    /// <summary>Antes/después por nombre de columna, sin las columnas de auditoría (ya constan en la fila de <c>audit_logs</c>).</summary>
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
            // Borrado lógico: el "antes" es la fila como estaba; el "después" no existe.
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

        return JsonSerializer.Serialize(new { before = before.Count == 0 ? null : before, after = after.Count == 0 ? null : after });
    }

    /// <summary>Valor para el antes/después; las columnas marcadas con <see cref="AuditIgnoreAttribute"/> constan por su nombre, nunca con su valor.</summary>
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
            // Remove() → UPDATE de deleted_at/deleted_by; el resto de la fila no se toca.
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
