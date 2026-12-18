using AcademyPlatform.Modules.Billing.Features.RegisterPayment;
using AcademyPlatform.Modules.Billing.Persistence;

namespace AcademyPlatform.UnitTests.Billing;

[Trait("Category", "Unit")]
public sealed class RegisterPaymentValidatorTests
{
    private static readonly Guid Payer = Guid.CreateVersion7();
    private static readonly Guid ChargeA = Guid.CreateVersion7();
    private static readonly Guid ChargeB = Guid.CreateVersion7();

    // [Unit] HU-05.01, criterion 3: the allocations add up to the payment exactly (no credit), each once and above zero.
    [Theory]
    [InlineData(100000, 40000, 60000, null)]
    [InlineData(100000, 40000, 50000, "Allocations")]
    [InlineData(100000, 40000, 70000, "Allocations")]
    [InlineData(100000, 100000, 0, "Allocations[1].Amount")]
    [InlineData(100000.005, 40000, 60000.005, "Amount")]
    [InlineData(0, 0, 0, "Amount")]
    public void The_allocations_add_up_to_the_payment(decimal amount, decimal first, decimal second, string? field)
    {
        var result = new RegisterPaymentValidator().Validate(Request(amount, PaymentMethod.Nequi, (ChargeA, first), (ChargeB, second)));

        Assert.Equal(field is null, result.IsValid);
        if (field is not null)
        {
            Assert.Contains(field, result.Errors.Select(e => e.PropertyName));
        }
    }

    // [Unit] HU-05.01, criterion 3: a charge appears once, with at least one allocation, and the method is one of the five.
    [Fact]
    public void The_shape_is_checked()
    {
        var validator = new RegisterPaymentValidator();

        Assert.Contains("Allocations", Fields(validator.Validate(Request(100, PaymentMethod.Cash, (ChargeA, 50), (ChargeA, 50)))));
        Assert.Contains("Allocations", Fields(validator.Validate(Request(100, PaymentMethod.Cash))));
        Assert.Contains("Method", Fields(validator.Validate(Request(100, (PaymentMethod)9, (ChargeA, 100)))));
        Assert.Contains("PayerGuardianId", Fields(validator.Validate(Request(100, PaymentMethod.Cash, (ChargeA, 100)) with { PayerGuardianId = null })));
        Assert.Contains("PaidOn", Fields(validator.Validate(Request(100, PaymentMethod.Cash, (ChargeA, 100)) with { PaidOn = null })));
        Assert.Contains("Reference", Fields(validator.Validate(Request(100, PaymentMethod.Cash, (ChargeA, 100)) with { Reference = new string('a', 101) })));
        Assert.Contains("Notes", Fields(validator.Validate(Request(100, PaymentMethod.Cash, (ChargeA, 100)) with { Notes = new string('a', 501) })));
        Assert.True(validator.Validate(Request(100, PaymentMethod.Card, (ChargeA, 100)) with { Reference = "M98765432", Notes = "Lo entregó la abuela" }).IsValid);
    }

    // [Unit] HU-05.01, criterion 4: the Idempotency-Key header is required, 1 to 100 characters.
    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData(" ", false)]
    [InlineData("00000000-0000-0000-0000-000000000001", true)]
    public void The_idempotency_key_is_required(string? key, bool valid) =>
        Assert.Equal(valid, IdempotencyKey.Check(key) is null);

    // [Unit] HU-05.01, criterion 4: a key longer than 100 characters is rejected on its field.
    [Fact]
    public void A_long_idempotency_key_is_rejected()
    {
        Assert.Null(IdempotencyKey.Check(new string('k', 100)));
        Assert.Equal(("VALIDATION_ERROR", "idempotencyKey"), IdempotencyKey.Check(new string('k', 101)) is { } error ? (error.Code, error.Field) : default);
    }

    private static IEnumerable<string> Fields(FluentValidation.Results.ValidationResult result) => result.Errors.Select(e => e.PropertyName);

    private static RegisterPaymentRequest Request(decimal amount, PaymentMethod method, params (Guid Charge, decimal Amount)[] allocations) =>
        new(Payer, amount, method, null, new DateOnly(2026, 12, 5), null, [.. allocations.Select(a => new AllocationRequest(a.Charge, a.Amount))]);
}
