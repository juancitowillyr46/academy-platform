using AcademyPlatform.Shared.Kernel.Results;

namespace AcademyPlatform.Modules.Billing.Contracts;

/// <summary>What registering a player needs from Billing: every player ends up enrolled (HU-04.11).</summary>
public interface IEnrollPlayer
{
    /// <summary>
    /// Enrolls a player already saved, inside the caller's transaction, and returns the id of the enrollment.
    /// Without a choice: no charges, from <paramref name="joinedAt"/>, billing day 5.
    /// </summary>
    public Task<Result<Guid>> EnrollAsync(Guid playerId, EnrollmentChoice? choice, DateOnly joinedAt, DateOnly today, CancellationToken ct);
}

/// <summary>The same data as <c>POST /enrollments</c>, unchecked: Billing validates it.</summary>
public sealed record EnrollmentChoice(Guid? PackageId, IReadOnlyList<Guid?>? ConceptIds, int? BillingDay, DateOnly? StartDate);
