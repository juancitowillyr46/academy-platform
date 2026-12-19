namespace AcademyPlatform.Modules.People.Features.GetPlayersSummary;

/// <summary>The active players: how many joined this month, are up to date and have something overdue; the last two are null for VIEWER.</summary>
public sealed record PlayersSummaryResponse(int Active, int JoinedThisMonth, int? UpToDate, int? Overdue);
