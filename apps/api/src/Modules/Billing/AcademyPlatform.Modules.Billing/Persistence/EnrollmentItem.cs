using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Billing.Persistence;

/// <summary>A monthly concept of an enrollment, with the prices agreed then. Never deleted: <see cref="VoidedAt"/> stops it.</summary>
public sealed class EnrollmentItem : ITenantEntity, IAuditable
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid EnrollmentId { get; set; }
    public Guid ConceptId { get; set; }
    public decimal Price { get; set; }
    public decimal? RegularPrice { get; set; }
    public string? PromoUntilPeriod { get; set; }
    public string? DiscountReason { get; set; }
    public string StartPeriod { get; set; } = "";
    public string? EndPeriod { get; set; }
    public DateTimeOffset? VoidedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class EnrollmentItemConfiguration : IEntityTypeConfiguration<EnrollmentItem>
{
    public void Configure(EntityTypeBuilder<EnrollmentItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("enrollment_items", t =>
        {
            t.HasCheckConstraint("ck_enrollment_items_price", "price >= 0");
            t.HasCheckConstraint("ck_enrollment_items_regular_price", "regular_price >= 0");
            t.HasCheckConstraint("ck_enrollment_items_promo_until_period", "promo_until_period ~ '^[0-9]{4}-[0-9]{2}$'");
            t.HasCheckConstraint("ck_enrollment_items_start_period", "start_period ~ '^[0-9]{4}-[0-9]{2}$'");
            t.HasCheckConstraint("ck_enrollment_items_end_period", "end_period ~ '^[0-9]{4}-[0-9]{2}$'");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.TenantId).ValueGeneratedNever();
        builder.Property(x => x.Price).HasPrecision(12, 2);
        builder.Property(x => x.RegularPrice).HasPrecision(12, 2);
        builder.HasAlternateKey(x => new { x.TenantId, x.Id }).HasName("ak_enrollment_items_tenant_id_id");
        builder.HasOne<Enrollment>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.EnrollmentId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<BillingConcept>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.ConceptId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        builder.ConfigureAudit();
    }
}
