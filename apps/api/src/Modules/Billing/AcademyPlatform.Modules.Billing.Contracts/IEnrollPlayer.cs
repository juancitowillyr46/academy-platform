using AcademyPlatform.Shared.Kernel.Results;

namespace AcademyPlatform.Modules.Billing.Contracts;

public interface IEnrollPlayer
{
    /// <summary>
    /// Enrolls a player already saved, inside the caller's transaction, and returns the id of the enrollment.
    /// Without a choice: no charges, from <paramref name="joinedAt"/>, billing day 5.
    /// </summary>
    public Task<Result<Guid>> EnrollAsync(Guid playerId, EnrollmentChoice? choice, DateOnly joinedAt, DateOnly today, CancellationToken ct);
}

/// <summary>Unchecked: Billing validates it.</summary>
public sealed record EnrollmentChoice(Guid? PackageId, IReadOnlyList<Guid?>? ConceptIds, int? BillingDay, DateOnly? StartDate);
