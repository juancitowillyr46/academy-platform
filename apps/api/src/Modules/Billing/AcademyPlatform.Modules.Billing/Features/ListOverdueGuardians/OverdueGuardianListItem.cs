using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.Modules.Billing.Features.ListOverdueGuardians;

public sealed record OverdueGuardianListItem(Guid GuardianId, string? FullName, decimal Overdue, DateOnly OldestDueDate, IReadOnlyList<OverduePlayer> Players);

/// <summary><c>Categories</c>: one per overdue charge, so a category may repeat; oldest due date first.</summary>
public sealed record OverduePlayer(Guid PlayerId, string? FirstName, IReadOnlyList<ConceptCategory> Categories);
