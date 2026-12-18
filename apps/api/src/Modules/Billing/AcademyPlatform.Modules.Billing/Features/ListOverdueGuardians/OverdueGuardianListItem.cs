using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.Modules.Billing.Features.ListOverdueGuardians;

/// <summary>A responsible guardian with something overdue, and the players it is owed for (HU-05.02).</summary>
public sealed record OverdueGuardianListItem(Guid GuardianId, string? FullName, decimal Overdue, DateOnly OldestDueDate, IReadOnlyList<OverduePlayer> Players);

/// <summary><c>Categories</c>: one per overdue charge, repeated when two charges share it, oldest due date first.</summary>
public sealed record OverduePlayer(Guid PlayerId, string? FirstName, IReadOnlyList<ConceptCategory> Categories);
