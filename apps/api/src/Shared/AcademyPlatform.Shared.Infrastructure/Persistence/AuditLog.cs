using AcademyPlatform.Shared.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

public enum AuditActorType { User, System }

public enum AuditAction { Create, Update, Delete, Restore, Login, Invite }

/// <summary>Historial inmutable: sin <c>updated_at</c>. Solo lo crea el interceptor de auditoría (regla [Arq] <c>AuditRules</c>).</summary>
public sealed class AuditLog : ITenantEntity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid? UserId { get; set; }
    public AuditActorType ActorType { get; set; }
    public AuditAction Action { get; set; }
    public string Entity { get; set; } = "";
    public Guid? EntityId { get; set; }
    public string? Changes { get; set; }
    public string? RequestId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

internal sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("audit_logs", t =>
        {
            t.HasCheckConstraint("ck_audit_logs_actor_type", InList<AuditActorType>("actor_type"));
            t.HasCheckConstraint("ck_audit_logs_action", InList<AuditAction>("action"));
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Changes).HasColumnType("jsonb");
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
        builder.HasIndex(x => new { x.TenantId, x.CreatedAt });
    }

    private static string InList<TEnum>(string column)
        where TEnum : struct, Enum =>
        $"{column} in ({string.Join(", ", UpperSnake.GetCodes(typeof(TEnum)).Select(v => $"'{v}'"))})";
}
