using AcademyPlatform.Modules.Billing.Features.RemoveCharges;

namespace AcademyPlatform.UnitTests.Billing;

[Trait("Category", "Unit")]
public sealed class RemoveChargesValidatorTests
{
    // [Unit] HU-04.09, criterion 5: the reason has 1 to 200 characters.
    [Theory]
    [InlineData(null, 1, false)]
    [InlineData("", 1, false)]
    [InlineData(" ", 3, false)]
    [InlineData("a", 201, false)]
    [InlineData("a", 200, true)]
    public void The_reason_is_required(string? text, int times, bool valid)
    {
        string? reason = text is null ? null : string.Concat(Enumerable.Repeat(text, times));

        var result = new RemoveChargesValidator().Validate(new RemoveChargesRequest(reason));

        Assert.Equal(valid, result.IsValid);
        Assert.All(result.Errors, e => Assert.Equal("Reason", e.PropertyName));
    }
}
