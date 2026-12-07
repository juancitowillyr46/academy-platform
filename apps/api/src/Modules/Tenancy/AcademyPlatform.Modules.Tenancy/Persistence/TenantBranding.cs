using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Tenancy.Persistence;

/// <summary>White label (1 to 1 with <c>tenants</c>).</summary>
public sealed class TenantBranding : ITenantEntity, IAuditable
{
    public Guid TenantId { get; set; }
    /// <summary>Visible name chosen in HU-08.01; <c>null</c> shows the academy's name (HU-01.10).</summary>
    public string? DisplayName { get; set; }
    public string? LogoPath { get; set; }
    public string? IconPath { get; set; }
    public string? PrimaryColor { get; set; }
    public string? SecondaryColor { get; set; }
    public string? CustomDomain { get; set; }
    public DateTimeOffset? CustomDomainVerifiedAt { get; set; }
    public string? EmailSenderName { get; set; }
    public string? ReplyToEmail { get; set; }
    public string? WhatsappNumber { get; set; }
    public string? ReceiptFooter { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class TenantBrandingConfiguration : IEntityTypeConfiguration<TenantBranding>
{
    public void Configure(EntityTypeBuilder<TenantBranding> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("tenant_branding", t =>
        {
            t.HasCheckConstraint("ck_tenant_branding_primary_color", "primary_color ~ '^#[0-9A-Fa-f]{6}$'");
            t.HasCheckConstraint("ck_tenant_branding_secondary_color", "secondary_color ~ '^#[0-9A-Fa-f]{6}$'");
        });
        builder.HasKey(x => x.TenantId);
        builder.HasOne<Tenant>().WithOne().HasForeignKey<TenantBranding>(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.CustomDomain).IsUnique().HasFilter("custom_domain is not null");
        builder.ConfigureAudit();
    }
}
