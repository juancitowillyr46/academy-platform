using AcademyPlatform.Modules.People.Features.CorrectPerson;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;

namespace AcademyPlatform.UnitTests.People;

public class CorrectPersonValidatorTests
{
    private static readonly CorrectPersonRequest Empty = new(null, null, null, null, null, null, null, null);

    // [Unit] HU-02.10, criterion 4.
    [Fact]
    public async Task Each_field_is_checked()
    {
        Assert.Empty(await ErrorsAsync(new("Juan", "Pérez", DocumentType.Ti, "ab123", new DateOnly(2016, 5, 14), "+573101234567", "juan@mail.test", null)));
        Assert.Empty(await ErrorsAsync(Empty with { Phone = "+573101234567" }));
        Assert.Equal(["FirstName"], await ErrorsAsync(Empty with { FirstName = " " }));
        Assert.Equal(["LastName"], await ErrorsAsync(Empty with { LastName = new string('a', 101) }));
        Assert.Equal(["DocumentType"], await ErrorsAsync(Empty with { DocumentType = (DocumentType)99 }));
        Assert.Equal(["DocumentNumber"], await ErrorsAsync(Empty with { DocumentNumber = "12" }));
        Assert.Equal(["BirthDate"], await ErrorsAsync(Empty with { BirthDate = new DateOnly(2027, 1, 1) }));
        Assert.Equal(["BirthDate"], await ErrorsAsync(Empty with { BirthDate = new DateOnly(1899, 12, 31) }));
        Assert.Equal(["Phone"], await ErrorsAsync(Empty with { Phone = "" }));
        Assert.Equal(["Email"], await ErrorsAsync(Empty with { Email = "" }));
        Assert.Equal(["body"], await ErrorsAsync(Empty));
    }

    // [Unit] HU-02.13, criterion 1: the eight document types, PPT, PEP and FOREIGN_ID included; another value fails.
    [Fact]
    public async Task Every_document_type_is_accepted()
    {
        Assert.Equal(["Cc", "Ti", "Rc", "Ce", "Pa", "Ppt", "Pep", "ForeignId"], Enum.GetNames<DocumentType>());
        foreach (DocumentType type in Enum.GetValues<DocumentType>())
        {
            Assert.Empty(await ErrorsAsync(Empty with { DocumentType = type }));
        }

        Assert.Equal(["DocumentType"], await ErrorsAsync(Empty with { DocumentType = (DocumentType)99 }));
    }

    private static async Task<string[]> ErrorsAsync(CorrectPersonRequest request) =>
        [.. (await new CorrectPersonValidator(new FixedClock()).ValidateAsync(request)).Errors.Select(e => e.PropertyName)];

    private sealed class FixedClock : IAcademyClock
    {
        public Task<DateOnly> TodayAsync(CancellationToken ct = default) => Task.FromResult(new DateOnly(2026, 12, 3));

        public Task<TimeZoneInfo> TimeZoneAsync(CancellationToken ct) => Task.FromResult(TimeZoneInfo.Utc);
    }
}
