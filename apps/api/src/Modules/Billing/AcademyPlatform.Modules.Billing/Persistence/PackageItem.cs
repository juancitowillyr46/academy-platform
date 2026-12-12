using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Billing.Persistence;

/// <summary>A concept inside a package. A pure relation: deleted for real, kept in <c>audit_logs</c>; it stays when the package is soft deleted.</summary>
public sealed class PackageItem : ITenantEntity, IAuditable
{
    public Guid PackageId { get; set; }
    public Guid ConceptId { get; set; }
    public Guid TenantId { get; set; }
    public decimal? Price { get; set; }
    public short? PromoMonths { get; set; }
    public short Quantity { get; set; } = 1;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class PackageItemConfiguration : IEntityTypeConfiguration<PackageItem>
{
    public void Configure(EntityTypeBuilder<PackageItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("package_items", t =>
        {
            t.HasCheckConstraint("ck_package_items_price", "price >= 0");
            t.HasCheckConstraint("ck_package_items_promo_months", "promo_months > 0");
            t.HasCheckConstraint("ck_package_items_quantity", "quantity > 0");
        });
        builder.HasKey(x => new { x.PackageId, x.ConceptId });
        builder.Property(x => x.Price).HasPrecision(12, 2);
        builder.Property(x => x.Quantity).HasDefaultValue((short)1).ValueGeneratedNever();
        builder.HasOne<EnrollmentPackage>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.PackageId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<BillingConcept>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.ConceptId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        builder.ConfigureAudit();
    }
}
