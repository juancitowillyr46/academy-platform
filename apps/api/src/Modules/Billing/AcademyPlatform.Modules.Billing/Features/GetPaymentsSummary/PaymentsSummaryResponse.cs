namespace AcademyPlatform.Modules.Billing.Features.GetPaymentsSummary;

/// <summary>Reversed payments do not count.</summary>
public sealed record PaymentsSummaryResponse(decimal Total, int Count);
