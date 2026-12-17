using FluentValidation;

namespace AcademyPlatform.Modules.Billing.Features.RegisterPayment;

public sealed class RegisterPaymentValidator : AbstractValidator<RegisterPaymentRequest>
{
    public RegisterPaymentValidator()
    {
        RuleFor(x => x.PayerGuardianId).NotNull();
        RuleFor(x => x.Amount).Money();
        RuleFor(x => x.Method).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
        RuleFor(x => x.Reference).MaximumLength(100).Matches("^\\P{Cc}*\\z").WithMessage("El texto no es válido.");
        RuleFor(x => x.PaidOn).NotNull();
        RuleFor(x => x.Notes).MaximumLength(500);
        RuleFor(x => x.Allocations).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Aplica el pago al menos a un cobro.")
            .Must(a => a!.Select(x => x.ChargeId).Distinct().Count() == a!.Count).WithMessage("Cada cobro va una sola vez.");
        RuleForEach(x => x.Allocations).ChildRules(allocation =>
        {
            allocation.RuleFor(x => x.ChargeId).NotNull();
            allocation.RuleFor(x => x.Amount).Money();
        });
        RuleFor(x => x.Allocations)
            .Must((request, allocations) => allocations!.Sum(a => a.Amount ?? 0) == request.Amount)
            .When(x => x.Amount is not null && x.Allocations is { Count: > 0 })
            .WithMessage("Los abonos deben sumar el valor del pago: no hay saldo a favor.");
    }
}

internal static class MoneyRules
{
    private const decimal Largest = 9_999_999_999.99m; // the columns are numeric(12,2)

    /// <summary>More than zero, with at most two decimals.</summary>
    public static IRuleBuilderOptions<T, decimal?> Money<T>(this IRuleBuilderInitial<T, decimal?> rule) =>
        rule.Cascade(CascadeMode.Stop).NotNull().GreaterThan(0).LessThanOrEqualTo(Largest)
            .Must(value => decimal.Round(value!.Value, 2) == value).WithMessage("El valor admite hasta dos decimales.");
}
