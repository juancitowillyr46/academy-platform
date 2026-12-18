using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Billing.Persistence;

/// <summary>
/// The last receipt number of an academy (HU-05.01). Taken in the transaction of the payment: a failed payment does not use
/// its number, so there are no gaps.
/// </summary>
public sealed class ReceiptCounter : ITenantEntity, IAuditable
{
    public Guid TenantId { get; set; }
    public int LastNumber { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class ReceiptCounterConfiguration : IEntityTypeConfiguration<ReceiptCounter>
{
    public void Configure(EntityTypeBuilder<ReceiptCounter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("receipt_counters", t => t.HasCheckConstraint("ck_receipt_counters_last_number", "last_number > 0"));
        builder.HasKey(x => x.TenantId);
        builder.Property(x => x.TenantId).ValueGeneratedNever();
        builder.ConfigureAudit();
    }
}
