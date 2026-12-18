namespace AcademyPlatform.Modules.Billing.Contracts;

/// <summary>What People needs to know about money: to delete a player or a guardian (HU-04.03, HU-05.01), to search (HU-04.10) and to show the player file (HU-05.02).</summary>
public interface IPlayerCharges
{
    /// <summary>Whether the player has charges that are not void.</summary>
    public Task<bool> HasChargesAsync(Guid playerId, CancellationToken ct);

    /// <summary>The players with a monthly item in force or a charge that is not void.</summary>
    public Task<IReadOnlyList<Guid>> PlayersWithChargesAsync(CancellationToken ct);

    /// <summary>Which of these guardians answer for a charge that is not void.</summary>
    public Task<IReadOnlyList<Guid>> ResponsibleAmongAsync(IReadOnlyList<Guid> guardianIds, CancellationToken ct);

    /// <summary>Which of these guardians made a payment, reversed or not.</summary>
    public Task<IReadOnlyList<Guid>> PayersAmongAsync(IReadOnlyList<Guid> guardianIds, CancellationToken ct);

    /// <summary>What the player owes; <paramref name="today"/> is the date of the academy.</summary>
    public Task<PlayerBalance> BalanceAsync(Guid playerId, DateOnly today, CancellationToken ct);

    /// <summary>Ends the open enrollment of the player. Saved by the caller's <c>SaveChanges</c>.</summary>
    public Task EndEnrollmentsAsync(Guid playerId, CancellationToken ct);
}

/// <summary>What a player owes and how much of it is overdue, with the number of charges of each (HU-05.02).</summary>
public sealed record PlayerBalance(decimal Pending, int PendingCount, decimal Overdue, int OverdueCount);
