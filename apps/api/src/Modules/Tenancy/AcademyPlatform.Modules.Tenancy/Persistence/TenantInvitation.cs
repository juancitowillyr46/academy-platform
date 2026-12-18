using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Tenancy.Persistence;

public sealed class TenantInvitation : ITenantEntity, IAuditable
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Email { get; set; } = "";
    public InvitationRole Role { get; set; }
    [AuditIgnore]
    public string TokenHash { get; set; } = "";
    public Guid? InvitedBy { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? AcceptedAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class TenantInvitationConfiguration : IEntityTypeConfiguration<TenantInvitation>
{
    public void Configure(EntityTypeBuilder<TenantInvitation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("tenant_invitations", t =>
        {
            t.HasCheckConstraint("ck_tenant_invitations_role", AuditColumns.InList<InvitationRole>("role"));
            t.HasCheckConstraint("ck_tenant_invitations_email", "email = lower(email)");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        KeepTenantIndexThatEfWouldDrop(builder);
        builder.HasIndex(x => new { x.TenantId, x.Email }).IsUnique().HasFilter("accepted_at is null and revoked_at is null and role <> 'OWNER'");
        builder.HasIndex(x => x.TokenHash).IsUnique();
        builder.ConfigureAudit();
    }

    private static void KeepTenantIndexThatEfWouldDrop(EntityTypeBuilder<TenantInvitation> builder) => builder.HasIndex(x => x.TenantId);
}
