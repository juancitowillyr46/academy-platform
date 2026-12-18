namespace AcademyPlatform.Modules.Billing.Features.GetPaymentsSummary;

/// <summary>What the academy received in a day and in how many payments, without the reversed ones.</summary>
public sealed record PaymentsSummaryResponse(decimal Total, int Count);
