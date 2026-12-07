using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.People.Persistence;

/// <summary>A position a player plays; at most one primary (HU-02.05). A pure relation: deleted for real, kept in <c>audit_logs</c>.</summary>
public sealed class PlayerPosition : ITenantEntity, IAuditable
{
    public Guid PlayerId { get; set; }
    public Position Position { get; set; }
    public Guid TenantId { get; set; }
    public bool IsPrimary { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class PlayerPositionConfiguration : IEntityTypeConfiguration<PlayerPosition>
{
    public void Configure(EntityTypeBuilder<PlayerPosition> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("player_positions", t => t.HasCheckConstraint("ck_player_positions_position", AuditColumns.InList<Position>("position")));
        builder.HasKey(x => new { x.PlayerId, x.Position });
        builder.HasOne<Player>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.PlayerId }).HasPrincipalKey(x => new { x.TenantId, x.PersonId })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.PlayerId).IsUnique().HasFilter("is_primary").HasDatabaseName("ix_player_positions_primary");
        builder.ConfigureAudit();
    }
}
