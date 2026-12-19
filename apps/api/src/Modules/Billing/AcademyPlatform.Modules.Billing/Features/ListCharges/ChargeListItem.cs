using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.Modules.Billing.Features.ListCharges;

/// <summary>A charge with its balance. <c>PaidOn</c>: the day it was paid off. <c>IsOverdue</c>: it has a balance and its due date passed in the academy's time zone.</summary>
public sealed record ChargeListItem(
    Guid Id,
    Guid? PlayerId,
    string? PlayerName,
    Guid ResponsibleGuardianId,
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
