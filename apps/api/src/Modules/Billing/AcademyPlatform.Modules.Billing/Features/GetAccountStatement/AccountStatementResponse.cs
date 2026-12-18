using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.Modules.Billing.Features.GetAccountStatement;

/// <summary>What a guardian owes as responsible, by player, and the last payments they made (HU-05.03).</summary>
public sealed record AccountStatementResponse(
    StatementGuardian Guardian,
    StatementTotals Totals,
    IReadOnlyList<StatementPlayer> Players,
    IReadOnlyList<StatementPayment> RecentPayments);

public sealed record StatementGuardian(Guid Id, string? FullName);

public sealed record StatementTotals(decimal Pending, decimal Overdue);

/// <summary>The player is empty for the charges of the guardian that belong to no player.</summary>
public sealed record StatementPlayer(Guid? PlayerId, string? FullName, IReadOnlyList<StatementCharge> Charges);

public sealed record StatementCharge(Guid Id, string Description, decimal Amount, decimal Paid, decimal Balance, DateOnly DueDate, bool IsOverdue);

public sealed record StatementPayment(Guid Id, DateOnly PaidOn, PaymentMethod Method, IReadOnlyList<string> Concepts, decimal Amount, PaymentStatus Status);
