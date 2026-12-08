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
        Assert.Empty(await ErrorsAsync(new UpdatePlayerRequest(PlayerStatus.Graduated, null)));
        Assert.Empty(await ErrorsAsync(new UpdatePlayerRequest(null, new DateOnly(2023, 3, 1))));
        Assert.Equal(["Status"], await ErrorsAsync(new UpdatePlayerRequest(null, null)));
        Assert.Equal(["Status"], await ErrorsAsync(new UpdatePlayerRequest((PlayerStatus)99, null)));
        Assert.Equal(["JoinedAt"], await ErrorsAsync(new UpdatePlayerRequest(null, new DateOnly(2026, 12, 4))));
    }

    private static async Task<string[]> ErrorsAsync(UpdatePlayerRequest request) =>
        [.. (await new UpdatePlayerValidator(new FixedClock()).ValidateAsync(request)).Errors.Select(e => e.PropertyName)];

    private sealed class FixedClock : IAcademyClock
    {
        public Task<DateOnly> TodayAsync(CancellationToken ct = default) => Task.FromResult(new DateOnly(2026, 12, 3));
    }
}
