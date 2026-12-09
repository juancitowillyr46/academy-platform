using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Billing.Persistence;

/// <summary>Something the academy charges for (HU-04.01). A catalog: soft deleted.</summary>
public sealed class BillingConcept : ITenantEntity, IAuditable, ISoftDeletable
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public ConceptCategory Category { get; set; }
    public BillingPeriod BillingPeriod { get; set; }
    public decimal DefaultPrice { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }
}

public sealed class BillingConceptConfiguration : IEntityTypeConfiguration<BillingConcept>
{
    public void Configure(EntityTypeBuilder<BillingConcept> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("billing_concepts", t =>
        {
            t.HasCheckConstraint("ck_billing_concepts_category", AuditColumns.InList<ConceptCategory>("category"));
            t.HasCheckConstraint("ck_billing_concepts_billing_period", AuditColumns.InList<BillingPeriod>("billing_period"));
            t.HasCheckConstraint("ck_billing_concepts_default_price", "default_price >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.TenantId).ValueGeneratedNever();
        builder.Property(x => x.DefaultPrice).HasPrecision(12, 2);
        builder.Property(x => x.IsActive).HasDefaultValue(true).ValueGeneratedNever();
        builder.HasAlternateKey(x => new { x.TenantId, x.Id }); // for the composite foreign keys of the tables that use a concept
        builder.HasIndex(x => new { x.TenantId, x.Code }).IsUnique().HasFilter("deleted_at is null");
        builder.ConfigureAudit();
    }
}
