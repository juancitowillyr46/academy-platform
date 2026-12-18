using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Tenancy.Persistence;

/// <summary>User–academy membership (barrier B3).</summary>
public sealed class TenantMember : ITenantEntity, IAuditable
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid UserId { get; set; }
    public Guid? PersonId { get; set; }
    public MemberRole Role { get; set; }
    public MemberStatus Status { get; set; } = MemberStatus.Active;
    public DateTimeOffset JoinedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class TenantMemberConfiguration : IEntityTypeConfiguration<TenantMember>
{
    public void Configure(EntityTypeBuilder<TenantMember> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("tenant_members", t =>
        {
            t.HasCheckConstraint("ck_tenant_members_role", AuditColumns.InList<MemberRole>("role"));
            t.HasCheckConstraint("ck_tenant_members_status", AuditColumns.InList<MemberStatus>("status"));
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasAlternateKey(x => new { x.TenantId, x.Id }); // target of the composite foreign key of payments (HU-05.01)
        builder.Property(x => x.JoinedAt).HasDefaultValueSql("now()");
        builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TenantId, x.UserId }).IsUnique();
        builder.HasIndex(x => x.UserId);
        builder.ConfigureAudit();
    }
}
