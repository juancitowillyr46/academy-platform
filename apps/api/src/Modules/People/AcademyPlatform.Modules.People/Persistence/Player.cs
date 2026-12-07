using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.People.Persistence;

/// <summary>Player role (1 to 1 with <see cref="Person"/>).</summary>
public sealed class Player : ITenantEntity, IAuditable, ISoftDeletable
{
    public Guid PersonId { get; set; }
    public Guid TenantId { get; set; }
    public DominantFoot? DominantFoot { get; set; }
    public PlayerStatus Status { get; set; } = PlayerStatus.Active;
    public DateOnly JoinedAt { get; set; }

    /// <summary>Number of the league card, in capitals; it may repeat between players (HU-02.20).</summary>
    [AuditIgnore]
    public string? LeagueCardNumber { get; set; }
    [AuditIgnore]
    public string Attributes { get; set; } = "{}";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }
}

public sealed class PlayerConfiguration : IEntityTypeConfiguration<Player>
{
    public void Configure(EntityTypeBuilder<Player> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("players", t =>
        {
            t.HasCheckConstraint("ck_players_dominant_foot", AuditColumns.InList<DominantFoot>("dominant_foot"));
            t.HasCheckConstraint("ck_players_status", AuditColumns.InList<PlayerStatus>("status"));
        });
        builder.HasKey(x => x.PersonId);
        builder.Property(x => x.PersonId).ValueGeneratedNever();
        builder.Property(x => x.TenantId).ValueGeneratedNever();
        builder.Property(x => x.Attributes).HasColumnType("jsonb").HasDefaultValueSql("'{}'::jsonb");
        builder.HasAlternateKey(x => new { x.TenantId, x.PersonId });
        builder.HasOne<Person>().WithOne()
            .HasForeignKey<Player>(x => new { x.TenantId, x.PersonId }).HasPrincipalKey<Person>(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        builder.ConfigureAudit();
    }
}
