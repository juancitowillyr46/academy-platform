using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.People.Persistence;

/// <summary>Guardian of a player. Exactly one is primary: the one responsible for the account.</summary>
public sealed class GuardianLink : ITenantEntity, IAuditable
{
    public Guid GuardianId { get; set; }
    public Guid PlayerId { get; set; }
    public Guid TenantId { get; set; }
    public Relationship Relationship { get; set; }
    public bool IsPrimary { get; set; }
    public bool ReceivesNotifications { get; set; } = true;
    public bool IsEmergencyContact { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class GuardianLinkConfiguration : IEntityTypeConfiguration<GuardianLink>
{
    public void Configure(EntityTypeBuilder<GuardianLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("guardian_links", t => t.HasCheckConstraint("ck_guardian_links_relationship", AuditColumns.InList<Relationship>("relationship")));
        builder.HasKey(x => new { x.GuardianId, x.PlayerId });
        builder.Property(x => x.ReceivesNotifications).HasDefaultValue(true);
        builder.Property(x => x.IsEmergencyContact).HasDefaultValue(false);
        builder.HasOne<Guardian>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.GuardianId }).HasPrincipalKey(x => new { x.TenantId, x.PersonId })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Player>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.PlayerId }).HasPrincipalKey(x => new { x.TenantId, x.PersonId })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.PlayerId).IsUnique().HasFilter("is_primary").HasDatabaseName("ix_guardian_links_primary");
        builder.ConfigureAudit();
    }
}
