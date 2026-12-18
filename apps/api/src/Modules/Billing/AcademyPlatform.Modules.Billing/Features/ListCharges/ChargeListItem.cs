using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.Modules.Billing.Features.ListCharges;

/// <summary><c>PaidOn</c>: the day the balance reached zero. <c>IsOverdue</c>: still owed and past due on the academy's date.</summary>
public sealed record ChargeListItem(
    Guid Id,
    Guid? PlayerId,
    string? PlayerName,
    string Description,
    ConceptCategory Category,
    string? Period,
    decimal Amount,
    decimal Paid,
    decimal Balance,
    DateOnly DueDate,
    DateOnly? PaidOn,
    ChargeStatus Status,
    bool IsOverdue);
