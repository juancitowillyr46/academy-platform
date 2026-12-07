using AcademyPlatform.Modules.Tenancy.Features.RenameTenant;

namespace AcademyPlatform.UnitTests.Tenancy;

public class RenameTenantValidatorTests
{
    // [Unit] HU-01.10, criterion 2: the name is checked after trimming its ends.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void An_empty_name_is_invalid(string? name)
    {
        var validator = new RenameTenantValidator();
        Assert.Equal(["Name"], validator.Validate(new RenameTenantRequest(name!)).Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void The_name_has_at_most_100_characters_after_trimming()
    {
        var validator = new RenameTenantValidator();
        Assert.True(validator.Validate(new RenameTenantRequest(new string('a', 100))).IsValid);
        Assert.True(validator.Validate(new RenameTenantRequest($"  {new string('a', 100)}  ")).IsValid);
        Assert.Equal(["Name"], validator.Validate(new RenameTenantRequest(new string('a', 101))).Errors.Select(e => e.PropertyName));
    }
}
