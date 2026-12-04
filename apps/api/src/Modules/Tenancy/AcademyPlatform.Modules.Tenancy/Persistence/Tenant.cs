using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Tenancy.Persistence;

public sealed class Tenant : IAuditable
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public BusinessType BusinessType { get; set; } = BusinessType.Academy;
    public TenantStatus Status { get; set; } = TenantStatus.Active;
    public string? SuspendedReason { get; set; }
    public string Timezone { get; set; } = "America/Bogota";
    public string Currency { get; set; } = "COP";
    public string Settings { get; set; } = "{}";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("tenants", t =>
        {
            t.HasCheckConstraint("ck_tenants_business_type", AuditColumns.InList<BusinessType>("business_type"));
            t.HasCheckConstraint("ck_tenants_status", AuditColumns.InList<TenantStatus>("status"));
            t.HasCheckConstraint("ck_tenants_slug", "slug ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Timezone).HasDefaultValue("America/Bogota");
        builder.Property(x => x.Currency).HasDefaultValue("COP");
        builder.Property(x => x.Settings).HasColumnType("jsonb").HasDefaultValueSql("'{}'::jsonb");
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.ConfigureAudit();
    }
}
