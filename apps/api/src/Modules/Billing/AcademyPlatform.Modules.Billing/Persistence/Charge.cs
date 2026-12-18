using AcademyPlatform.Modules.Billing.Domain;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Billing.Persistence;

/// <summary>
/// What is owed. Never deleted: it is voided. The amount and the responsible guardian are historic: the trigger
/// <c>guard_charge</c> only lets the status and the void reason change.
/// </summary>
public sealed class Charge : ITenantEntity, IAuditable
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }

    /// <summary>The enrollment that created it; empty for a one-off charge.</summary>
    public Guid? EnrollmentId { get; set; }
    public Guid? EnrollmentItemId { get; set; }
    public Guid? PlayerId { get; set; }
    public Guid ConceptId { get; set; }
    public Guid ResponsibleGuardianId { get; set; }
    public string Description { get; set; } = "";
    public string? Period { get; set; }
    public decimal Amount { get; set; }
    public DateOnly DueDate { get; set; }
    public ChargeStatus Status { get; set; } = ChargeStatus.Pending;
    public string? VoidReason { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }

    /// <summary>Money was received: a payment leaves it PARTIAL or PAID; a free charge is born paid and does not count.</summary>
    public bool HasPayments => Status == ChargeStatus.Partial || (Status == ChargeStatus.Paid && Amount > 0);

    public void Void(string reason)
    {
        Status = ChargeStatus.Void;
        VoidReason = reason;
    }
}

public sealed class ChargeConfiguration : IEntityTypeConfiguration<Charge>
{
    public void Configure(EntityTypeBuilder<Charge> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("charges", t =>
        {
            t.HasCheckConstraint("ck_charges_amount", "amount >= 0");
            t.HasCheckConstraint("ck_charges_period", "period ~ '^[0-9]{4}-[0-9]{2}$'");
            t.HasCheckConstraint("ck_charges_status", AuditColumns.InList<ChargeStatus>("status"));
            t.HasCheckConstraint("ck_charges_void_reason", "status <> 'VOID' or void_reason is not null");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.TenantId).ValueGeneratedNever();
        builder.Property(x => x.Amount).HasPrecision(MoneyColumn.Precision, MoneyColumn.Scale);
        builder.HasOne<Enrollment>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.EnrollmentId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_charges_enrollments_tenant_id_enrollment_id");
        builder.HasOne<EnrollmentItem>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.EnrollmentItemId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_charges_enrollment_items_tenant_id_enrollment_item_id");
        builder.HasOne<BillingConcept>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.ConceptId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        // The foreign keys to players and guardians are added by the migration: Billing does not see People's entities.
        builder.HasIndex(x => new { x.EnrollmentItemId, x.Period }).IsUnique();
        builder.HasIndex(x => new { x.TenantId, x.PlayerId });
        builder.HasIndex(x => new { x.TenantId, x.ResponsibleGuardianId });
        builder.HasIndex(x => new { x.TenantId, x.DueDate });
        builder.ConfigureAudit();
    }
}
