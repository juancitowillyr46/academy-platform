using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Tenancy.Persistence;

/// <summary>Emisor de facturas y responsable de datos (1 a 1 con <c>tenants</c>).</summary>
public sealed class TenantLegalProfile
{
    public Guid TenantId { get; set; }
    public string LegalName { get; set; } = "";
    public string TaxIdType { get; set; } = "";
    public string TaxId { get; set; } = "";
    public string? TaxIdDv { get; set; }
    public string TaxRegime { get; set; } = "";
    public string Address { get; set; } = "";
    public string CityCode { get; set; } = "";
    public string? Phone { get; set; }
    public string Email { get; set; } = "";
    public string? DataPolicyVersion { get; set; }
    public string? DpaAcceptedVersion { get; set; }
    public DateTimeOffset? DpaAcceptedAt { get; set; }
    public string? InvoicingProvider { get; set; }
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
            t.HasCheckConstraint("ck_tenant_legal_profiles_tax_id_type", AuditColumns.InList("tax_id_type", "NIT", "CC"));
            t.HasCheckConstraint("ck_tenant_legal_profiles_tax_regime", AuditColumns.InList("tax_regime", "VAT_RESPONSIBLE", "NOT_VAT_RESPONSIBLE", "SIMPLE_REGIME"));
            t.HasCheckConstraint("ck_tenant_legal_profiles_invoicing_provider", AuditColumns.InList("invoicing_provider", "ALEGRA", "FACTUS", "DATAICO"));
        });
        builder.HasKey(x => x.TenantId);
        builder.HasOne<Tenant>().WithOne().HasForeignKey<TenantLegalProfile>(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        builder.ConfigureAudit();
    }
}
