namespace AcademyPlatform.Modules.Tenancy.Contracts;

/// <summary>Calendar of the academy of the request (<c>tenants.timezone</c>).</summary>
public interface IAcademyClock
{
    public Task<DateOnly> TodayAsync(CancellationToken ct);

    public Task<TimeZoneInfo> TimeZoneAsync(CancellationToken ct);
}
