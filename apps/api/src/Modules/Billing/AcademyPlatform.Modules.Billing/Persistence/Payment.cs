using AcademyPlatform.Modules.Billing.Domain;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Billing.Persistence;

/// <summary>
/// Money received, allocated to one or more charges. Never deleted: it is reversed. The trigger <c>guard_payment</c>
/// keeps it as it was registered, with what the receipt shows.
/// </summary>
public sealed class Payment : ITenantEntity, IAuditable
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid PayerGuardianId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public string? Reference { get; set; }

    /// <summary>The day the money arrived, as chosen; the time of the registration is <see cref="CreatedAt"/>.</summary>
    public DateOnly PaidOn { get; set; }

    [AuditIgnore]
    public string? Notes { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Confirmed;

    /// <summary>Consecutive per academy, without gaps (<see cref="ReceiptCounter"/>).</summary>
    public int ReceiptNumber { get; set; }
    public Guid RegisteredByMemberId { get; set; }

    /// <summary>Copied from the profile of who registered it: the receipt keeps it if the profile changes. Empty without a profile.</summary>
    [AuditIgnore]
    public string? RegisteredByName { get; set; }

    /// <summary>What the responsible guardians of the paid charges still owed right after this payment.</summary>
    public decimal PendingAfter { get; set; }
    public string IdempotencyKey { get; set; } = "";

    /// <summary>SHA-256 of the request: the same key with another request is rejected.</summary>
    public string RequestHash { get; set; } = "";
    public DateTimeOffset? ReversedAt { get; private set; }
    public Guid? ReversedByMemberId { get; private set; }

    [AuditIgnore]
    public string? ReversedByName { get; private set; }

    [AuditIgnore]
    public string? ReversalReason { get; private set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }

    public void Reverse(Guid memberId, string? memberName, string reason, DateTimeOffset now)
    {
        Status = PaymentStatus.Reversed;
        ReversedAt = now;
        ReversedByMemberId = memberId;
        ReversedByName = memberName;
        ReversalReason = reason;
    }
}

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("payments", t =>
        {
            t.HasCheckConstraint("ck_payments_amount", "amount > 0");
            t.HasCheckConstraint("ck_payments_method", AuditColumns.InList<PaymentMethod>("method"));
            t.HasCheckConstraint("ck_payments_status", AuditColumns.InList<PaymentStatus>("status"));
            t.HasCheckConstraint("ck_payments_receipt_number", "receipt_number > 0");
            t.HasCheckConstraint("ck_payments_pending_after", "pending_after >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.TenantId).ValueGeneratedNever();
        builder.Property(x => x.Amount).HasPrecision(MoneyColumn.Precision, MoneyColumn.Scale);
        builder.Property(x => x.PendingAfter).HasPrecision(MoneyColumn.Precision, MoneyColumn.Scale);
        builder.HasAlternateKey(x => new { x.TenantId, x.Id }).HasName("ak_payments_tenant_id_id");
        // The foreign keys to guardians and tenant_members are added by the migration: Billing does not see their entities.
        builder.HasIndex(x => new { x.TenantId, x.ReceiptNumber }).IsUnique();
        builder.HasIndex(x => new { x.TenantId, x.IdempotencyKey }).IsUnique();
        builder.HasIndex(x => new { x.TenantId, x.PayerGuardianId });
        builder.HasIndex(x => new { x.TenantId, x.PaidOn });
        builder.ConfigureAudit();
    }
}
