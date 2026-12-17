using AcademyPlatform.Modules.People.Features.LinkGuardian;
using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.UnitTests.People;

public class LinkGuardianValidatorTests
{
    private static readonly LinkGuardianRequest Valid = new(null, "Andrés", "Pérez", DocumentType.Cc, "79123456", "+573109999999", null, Relationship.Father, null);

    private static readonly LinkGuardianRequest Existing = new(Guid.CreateVersion7(), null, null, null, null, null, null, Relationship.Father, null);

    // [Unit] HU-02.03, criterion 7.
    [Fact]
    public void Valid_requests()
    {
        Assert.Empty(Errors(Valid));
        Assert.Empty(Errors(Existing));
    }

    // [Unit] Criterion 7.
    [Fact]
    public void Each_field_is_checked()
    {
        Assert.Equal(["FirstName"], Errors(Valid with { FirstName = " " }));
        Assert.Equal(["LastName"], Errors(Valid with { LastName = new string('a', 101) }));
        Assert.Equal(["DocumentType"], Errors(Valid with { DocumentType = null }));
        Assert.Equal(["DocumentNumber"], Errors(Valid with { DocumentNumber = "12" }));
        Assert.Equal(["Phone"], Errors(Valid with { Phone = "3101111111" }));
        Assert.Equal(["Email"], Errors(Valid with { Email = "correo" }));
        Assert.Equal(["Relationship"], Errors(Valid with { Relationship = null }));
        Assert.Equal(["ExistingGuardianId"], Errors(Existing with { Phone = "+573109999999" }));
    }

    // [Unit] Criterion 8.
    [Fact]
    public void Self_is_not_allowed()
    {
        Assert.Equal(["Relationship"], Errors(Valid with { Relationship = Relationship.Self }));
        Assert.Equal(["Relationship"], Errors(Existing with { Relationship = Relationship.Self }));
    }

    // [Unit] HU-02.24 contract: format is checked when sent; required effective phone is covered by integration.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Phone_format_is_checked_when_sent(bool receivesNotifications)
    {
        Assert.Empty(Errors(Valid with { Phone = null, ReceivesNotifications = receivesNotifications }));
        Assert.Equal(["Phone"], Errors(Valid with { Phone = "3101111111", ReceivesNotifications = receivesNotifications }));
        Assert.Empty(Errors(Existing with { ReceivesNotifications = receivesNotifications }));
    }

    private static string[] Errors(LinkGuardianRequest request) => [.. new LinkGuardianValidator().Validate(request).Errors.Select(e => e.PropertyName)];
}
