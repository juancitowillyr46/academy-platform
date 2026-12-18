using AcademyPlatform.Modules.People.Domain;
using AcademyPlatform.Modules.People.Features.RegisterPlayer;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;

namespace AcademyPlatform.UnitTests.People;

public class RegisterPlayerValidatorTests
{
    private static readonly DateOnly Today = new(2026, 12, 4);

    private static readonly PlayerData Player = new("Juan", "Pérez", new DateOnly(2016, 5, 14), DocumentType.Ti, "1088123456");

    private static readonly GuardianData Guardian = new(null, "María", "Gómez", DocumentType.Cc, "42123456", "+573101234567", null);

    // [Unit] HU-02.01, criterion 3.
    [Fact]
    public async Task Birth_date_is_required() =>
        Assert.Equal(["Player.BirthDate"], await ErrorsAsync(new(Player with { BirthDate = null }, Guardian, Relationship.Mother)));

    // [Unit] Criterion 9.
    [Theory]
    [InlineData("2026-12-04", true)]
    [InlineData("2026-12-05", false)]
    [InlineData("1899-12-31", false)]
    public async Task Birth_date_range(string date, bool valid) =>
        Assert.Equal(valid, (await ErrorsAsync(new(Player with { BirthDate = DateOnly.Parse(date, null) }, Guardian, Relationship.Mother))).Length == 0);

    // [Unit] Criterion 9.
    [Theory]
    [InlineData("12", false)]
    [InlineData("123", true)]
    [InlineData("AB12345678901234567X", true)]
    [InlineData("AB12345678901234567XY", false)]
    [InlineData("12.345", false)]
    [InlineData("12 345", false)]
    public async Task Document_format(string number, bool valid) =>
        Assert.Equal(valid ? [] : ["Player.DocumentNumber"], await ErrorsAsync(new(Player with { DocumentNumber = number }, Guardian, Relationship.Mother)));

    // [Unit] Criterion 10.
    [Theory]
    [InlineData(DocumentType.Cc, "ab1", false)]
    [InlineData(DocumentType.Ce, "AB1", true)]
    public async Task Player_and_guardian_are_different_people(DocumentType type, string number, bool valid) =>
        Assert.Equal(valid, (await ErrorsAsync(new(
            Player with { DocumentType = DocumentType.Cc, DocumentNumber = "AB1" },
            Guardian with { DocumentType = type, DocumentNumber = number },
            Relationship.Other))).Length == 0);

    // [Unit] Criterion 10: an adult from the birthday on.
    [Theory]
    [InlineData("2008-12-04", true)]
    [InlineData("2008-12-05", false)]
    public async Task Only_an_adult_is_their_own_guardian(string birthDate, bool adult)
    {
        var date = DateOnly.Parse(birthDate, null);

        Assert.Equal(adult, Age.IsAdult(date, Today));
        Assert.Equal(adult ? [] : ["Relationship"], await ErrorsAsync(new(Player with { BirthDate = date }, null, Relationship.Self)));
    }

    // [Unit] HU-02.23, criteria 2 and 3: every optional field of the player.
    [Fact]
    public async Task Optional_player_data_is_validated()
    {
        PlayerData player = Player with
        {
            Gender = (Gender)9,
            JoinedAt = Today.AddDays(1),
            Phone = "3101234567",
            Email = "correo",
            PrimaryPosition = (Position)9,
            DominantFoot = (DominantFoot)9,
            LeagueCardNumber = "AB 1",
        };

        Assert.Equal(
            ["Player.DominantFoot", "Player.Email", "Player.Gender", "Player.JoinedAt", "Player.LeagueCardNumber", "Player.Phone", "Player.PrimaryPosition"],
            (await ErrorsAsync(new(player, Guardian, Relationship.Mother))).Order(StringComparer.Ordinal));
    }

    // [Unit] HU-02.23, criterion 2: the rules of HU-02.05; a primary without others is accepted.
    [Theory]
    [InlineData(null, new[] { Position.Forward }, "Player.PrimaryPosition")]
    [InlineData(Position.Forward, new[] { Position.Forward }, "Player.OtherPositions")]
    [InlineData(Position.Forward, new[] { Position.Defender, Position.Defender }, "Player.OtherPositions")]
    [InlineData(Position.Forward, null, null)]
    public async Task Positions_at_registration(Position? primary, Position[]? others, string? field) =>
        Assert.Equal(
            field is null ? [] : [field],
            await ErrorsAsync(new(Player with { PrimaryPosition = primary, OtherPositions = others }, Guardian, Relationship.Mother)));

    private static async Task<string[]> ErrorsAsync(RegisterPlayerRequest request) =>
        [.. (await new RegisterPlayerValidator(new FixedClock()).ValidateAsync(request)).Errors.Select(e => e.PropertyName)];

    private sealed class FixedClock : IAcademyClock
    {
        public Task<DateOnly> TodayAsync(CancellationToken ct) => Task.FromResult(Today);

        public Task<TimeZoneInfo> TimeZoneAsync(CancellationToken ct) => Task.FromResult(TimeZoneInfo.Utc);
    }
}
