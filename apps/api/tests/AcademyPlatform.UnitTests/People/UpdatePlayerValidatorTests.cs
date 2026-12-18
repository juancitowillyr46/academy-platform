using AcademyPlatform.Modules.People.Features.UpdatePlayer;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;

namespace AcademyPlatform.UnitTests.People;

public class UpdatePlayerValidatorTests
{
    // [Unit] HU-02.12, criterion 6; HU-02.19: the status or the join date, at least one; the join date is not in the future.
    [Fact]
    public async Task The_status_is_required()
    {
        Assert.Empty(await ErrorsAsync(Request(status: PlayerStatus.Graduated)));
        Assert.Empty(await ErrorsAsync(Request(joinedAt: new DateOnly(2023, 3, 1))));
        Assert.Equal(["Status"], await ErrorsAsync(Request()));
        Assert.Equal(["Status"], await ErrorsAsync(Request(status: (PlayerStatus)99)));
        Assert.Equal(["JoinedAt"], await ErrorsAsync(Request(joinedAt: new DateOnly(2026, 12, 4))));
    }

    // [Unit] HU-02.05, criterion 2: positions without repeats, the primary not among the others, no others without a primary,
    // the two together and in the list; the foot in its list. A position or the foot alone is a valid request.
    [Fact]
    public async Task Positions_and_foot_are_checked()
    {
        Assert.Empty(await ErrorsAsync(Request(primary: Position.Midfielder, others: [Position.Forward, Position.Defender])));
        Assert.Empty(await ErrorsAsync(Request(others: [])));
        Assert.Empty(await ErrorsAsync(Request(foot: DominantFoot.Left)));
        Assert.Equal(["OtherPositions"], await ErrorsAsync(Request(primary: Position.Defender, others: [Position.Forward, Position.Forward])));
        Assert.Equal(["OtherPositions"], await ErrorsAsync(Request(primary: Position.Defender, others: [Position.Defender])));
        Assert.Equal(["PrimaryPosition"], await ErrorsAsync(Request(others: [Position.Forward])));
        Assert.Equal(["OtherPositions"], await ErrorsAsync(Request(primary: Position.Defender)));
        Assert.Equal(["PrimaryPosition"], await ErrorsAsync(Request(primary: (Position)99, others: [])));
        Assert.Equal(["OtherPositions[0]"], await ErrorsAsync(Request(primary: Position.Defender, others: [(Position)99])));
        Assert.Equal(["DominantFoot"], await ErrorsAsync(Request(foot: (DominantFoot)99)));
    }

    private static UpdatePlayerRequest Request(PlayerStatus? status = null, DateOnly? joinedAt = null, Position? primary = null, Position[]? others = null, DominantFoot? foot = null) =>
        new(status, joinedAt, primary, others, foot, null);

    private static async Task<string[]> ErrorsAsync(UpdatePlayerRequest request) =>
        [.. (await new UpdatePlayerValidator(new FixedClock()).ValidateAsync(request)).Errors.Select(e => e.PropertyName)];

    private sealed class FixedClock : IAcademyClock
    {
        public Task<DateOnly> TodayAsync(CancellationToken ct = default) => Task.FromResult(new DateOnly(2026, 12, 3));

        public Task<TimeZoneInfo> TimeZoneAsync(CancellationToken ct) => Task.FromResult(TimeZoneInfo.Utc);
    }
}
