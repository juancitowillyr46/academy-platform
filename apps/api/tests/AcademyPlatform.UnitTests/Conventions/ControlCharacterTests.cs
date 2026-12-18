using AcademyPlatform.Modules.Billing.Features.RegisterPayment;
using AcademyPlatform.Modules.Billing.Features.RemoveCharges;
using AcademyPlatform.Modules.Billing.Features.ReversePayment;
using AcademyPlatform.Modules.Tenancy.Features.CreateTenant;
using AcademyPlatform.Modules.Tenancy.Features.RenameTenant;
using FluentValidation.Results;
using Microsoft.Extensions.Options;

namespace AcademyPlatform.UnitTests.Conventions;

[Trait("Category", "Unit")]
public sealed class ControlCharacterTests
{
    private const char Null = (char)0;
    private const char Tab = (char)9;
    private const char LineBreak = (char)10;

    // [Unit] HU-00.13, criterion 5.
    [Theory]
    [InlineData("rename academy", "Name")]
    [InlineData("create academy", "Name")]
    [InlineData("remove charges", "Reason")]
    [InlineData("reverse payment", "Reason")]
    [InlineData("register payment", "Notes")]
    public void Control_characters_are_rejected(string useCase, string field)
    {
        Assert.All((char[])[Null, Tab, LineBreak], character => Assert.True(IsInvalid(Validate(useCase, $"Los{character}Pumas"), field)));
        Assert.False(IsInvalid(Validate(useCase, "Club Ñandú «Sub-12», año 2026 (100 %)"), field));
    }

    private static ValidationResult Validate(string useCase, string text) => useCase switch
    {
        "rename academy" => new RenameTenantValidator().Validate(new RenameTenantRequest(text)),
        "create academy" => new CreateTenantValidator(Options.Create(new SlugOptions())).Validate(new CreateTenantRequest(text, null, null, "owner@club.test")),
        "remove charges" => new RemoveChargesValidator().Validate(new RemoveChargesRequest(text)),
        "reverse payment" => new ReversePaymentValidator().Validate(new ReversePaymentRequest(text)),
        "register payment" => new RegisterPaymentValidator().Validate(new RegisterPaymentRequest(null, null, null, null, null, text, null)),
        _ => throw new ArgumentOutOfRangeException(nameof(useCase)),
    };

    private static bool IsInvalid(ValidationResult result, string field) => result.Errors.Any(e => e.PropertyName == field);
}
