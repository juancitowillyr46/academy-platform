using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Tenancy.Persistence;

/// <summary>Invoice issuer and data controller (1 to 1 with <c>tenants</c>).</summary>
public sealed class TenantLegalProfile : ITenantEntity, IAuditable
{
    public Guid TenantId { get; set; }
    public string LegalName { get; set; } = "";
    public TaxIdType TaxIdType { get; set; }
    public string TaxId { get; set; } = "";
    public string? TaxIdDv { get; set; }
    public TaxRegime TaxRegime { get; set; }
    public string Address { get; set; } = "";
    public string CityCode { get; set; } = "";
    public string? Phone { get; set; }
    public string Email { get; set; } = "";
    public string? DataPolicyVersion { get; set; }
    public string? DpaAcceptedVersion { get; set; }
    public DateTimeOffset? DpaAcceptedAt { get; set; }
    public InvoicingProvider? InvoicingProvider { get; set; }
    [AuditIgnore]
    public string? InvoicingCredentialsRef { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class TenantLegalProfileConfiguration : IEntityTypeConfiguration<TenantLegalProfile>
{
    public void Configure(EntityTypeBuilder<TenantLegalProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("tenant_legal_profiles", t =>
        {
            t.HasCheckConstraint("ck_tenant_legal_profiles_tax_id_type", AuditColumns.InList<TaxIdType>("tax_id_type"));
            t.HasCheckConstraint("ck_tenant_legal_profiles_tax_regime", AuditColumns.InList<TaxRegime>("tax_regime"));
            t.HasCheckConstraint("ck_tenant_legal_profiles_invoicing_provider", AuditColumns.InList<InvoicingProvider>("invoicing_provider"));
        });
        builder.HasKey(x => x.TenantId);
        builder.HasOne<Tenant>().WithOne().HasForeignKey<TenantLegalProfile>(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        builder.ConfigureAudit();
    }
}
