using AcademyPlatform.Modules.People.Features.ChangeGuardianLink;
using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.UnitTests.People;

public class ChangeGuardianLinkValidatorTests
{
    // [Unit] HU-02.04, criterion 7.
    [Fact]
    public void Each_field_is_checked()
    {
        Assert.Empty(Errors(new(true, null, null)));
        Assert.Empty(Errors(new(null, Relationship.Father, null)));
        Assert.Empty(Errors(new(null, null, false)));
        Assert.Equal(["IsPrimary"], Errors(new(false, null, null)));
        Assert.Equal(["Relationship"], Errors(new(null, (Relationship)99, null)));
        Assert.Equal(["body"], Errors(new(null, null, null)));
    }

    // [Unit] Criterion 8.
    [Fact]
    public void Self_is_not_allowed() => Assert.Equal(["Relationship"], Errors(new(true, Relationship.Self, null)));

    private static string[] Errors(ChangeGuardianLinkRequest request) => [.. new ChangeGuardianLinkValidator().Validate(request).Errors.Select(e => e.PropertyName)];
}
