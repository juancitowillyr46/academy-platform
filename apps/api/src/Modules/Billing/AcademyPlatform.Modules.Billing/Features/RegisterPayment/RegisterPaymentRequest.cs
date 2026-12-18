using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.Modules.Billing.Features.RegisterPayment;

/// <summary>A payment and how it is split among charges; the allocations add up to the amount (no credit).</summary>
public sealed record RegisterPaymentRequest(
    Guid? PayerGuardianId, decimal? Amount, PaymentMethod? Method, string? Reference, DateOnly? PaidOn, string? Notes, IReadOnlyList<AllocationRequest>? Allocations);

public sealed record AllocationRequest(Guid? ChargeId, decimal? Amount);
