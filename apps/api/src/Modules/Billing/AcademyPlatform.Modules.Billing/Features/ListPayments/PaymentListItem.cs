using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.Modules.Billing.Features.ListPayments;

/// <summary>A payment in a list (HU-05.02). Filtered by player, <c>Amount</c> and <c>Concepts</c> are only what was applied to that player.</summary>
public sealed record PaymentListItem(
    Guid Id,
    string ReceiptCode,
    string? PayerName,
    decimal Amount,
    PaymentMethod Method,
    DateOnly PaidOn,
    DateTimeOffset RegisteredAt,
    PaymentStatus Status,
    IReadOnlyList<string> Concepts);
