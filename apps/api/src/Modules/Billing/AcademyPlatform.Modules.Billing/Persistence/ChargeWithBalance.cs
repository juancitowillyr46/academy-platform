using AcademyPlatform.Shared.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Billing.Persistence;

/// <summary>A charge with what its confirmed payments covered (HU-05.02): the view <c>v_charge_balances</c>, read only.</summary>
public sealed class ChargeWithBalance : ITenantEntity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid? PlayerId { get; set; }
    public Guid ResponsibleGuardianId { get; set; }
    public ConceptCategory Category { get; set; }
    public string Description { get; set; } = "";
    public string? Period { get; set; }
    public decimal Amount { get; set; }
    public decimal Paid { get; set; }
    public decimal Balance { get; set; }
    public DateOnly DueDate { get; set; }

    /// <summary>The day it was paid off; empty while it has a balance, and for a free charge.</summary>
    public DateOnly? PaidOn { get; set; }
    public ChargeStatus Status { get; set; }

    /// <summary>The same rule as <see cref="ChargeWithBalanceQueries.Overdue"/>, for a row already read.</summary>
    public bool IsOverdue(DateOnly today) => Status is ChargeStatus.Pending or ChargeStatus.Partial && DueDate < today;
}

public sealed class ChargeWithBalanceConfiguration : IEntityTypeConfiguration<ChargeWithBalance>
{
    public void Configure(EntityTypeBuilder<ChargeWithBalance> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.HasNoKey().ToView("v_charge_balances");
    }
}

internal static class ChargeWithBalanceQueries
{
    public static IQueryable<ChargeWithBalance> Owed(this IQueryable<ChargeWithBalance> charges) =>
        charges.Where(c => c.Status == ChargeStatus.Pending || c.Status == ChargeStatus.Partial);

    /// <param name="charges">The charges to filter.</param>
    /// <param name="today">The date of the academy, not the one of the server.</param>
    public static IQueryable<ChargeWithBalance> Overdue(this IQueryable<ChargeWithBalance> charges, DateOnly today) =>
        charges.Owed().Where(c => c.DueDate < today);
}
