using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Billing.Persistence;

/// <summary>The part of a payment applied to one charge (HU-05.01). Never changes: <c>app_api</c> has no UPDATE on it.</summary>
public sealed class PaymentAllocation : ITenantEntity, IAuditable
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid PaymentId { get; set; }
    public Guid ChargeId { get; set; }
    public decimal Amount { get; set; }

    /// <summary>What the charge still owed right after this allocation, as the receipt shows it.</summary>
    public decimal BalanceAfter { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class PaymentAllocationConfiguration : IEntityTypeConfiguration<PaymentAllocation>
{
    public void Configure(EntityTypeBuilder<PaymentAllocation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("payment_allocations", t =>
        {
            t.HasCheckConstraint("ck_payment_allocations_amount", "amount > 0");
            t.HasCheckConstraint("ck_payment_allocations_balance_after", "balance_after >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.TenantId).ValueGeneratedNever();
        builder.Property(x => x.Amount).HasPrecision(12, 2);
        builder.Property(x => x.BalanceAfter).HasPrecision(12, 2);
        builder.HasOne<Payment>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.PaymentId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_payment_allocations_payments_tenant_id_payment_id");
        builder.HasOne<Charge>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.ChargeId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.PaymentId, x.ChargeId }).IsUnique();
        builder.HasIndex(x => new { x.TenantId, x.ChargeId });
        builder.ConfigureAudit();
    }
}
