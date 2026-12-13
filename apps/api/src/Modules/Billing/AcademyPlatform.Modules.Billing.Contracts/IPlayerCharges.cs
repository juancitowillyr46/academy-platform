namespace AcademyPlatform.Modules.Billing.Contracts;

/// <summary>What deleting a player or a guardian needs to know about money (HU-04.03).</summary>
public interface IPlayerCharges
{
    /// <summary>Whether the player has charges that are not void.</summary>
    public Task<bool> HasChargesAsync(Guid playerId, CancellationToken ct);

    /// <summary>Which of these guardians answer for a charge that is not void.</summary>
    public Task<IReadOnlyList<Guid>> ResponsibleAmongAsync(IReadOnlyList<Guid> guardianIds, CancellationToken ct);

    /// <summary>Ends the open enrollment of the player. Saved by the caller's <c>SaveChanges</c>.</summary>
    public Task EndEnrollmentsAsync(Guid playerId, CancellationToken ct);
}
