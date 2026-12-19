namespace AcademyPlatform.Modules.Billing.Features.GetMonthlySummary;

/// <summary>What was received in the month, how much of what is due in it is paid, what is overdue from before and the last six months.</summary>
public sealed record MonthlySummaryResponse(
    string Month, decimal Received, decimal Due, decimal Paid, decimal OverdueBefore, IReadOnlyList<MonthReceived> Months);

/// <summary>What was received in a month ("2026-12"), without the reversed payments.</summary>
public sealed record MonthReceived(string Month, decimal Received);
