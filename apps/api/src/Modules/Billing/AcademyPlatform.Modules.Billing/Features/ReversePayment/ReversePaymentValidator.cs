using AcademyPlatform.Shared.Infrastructure.Validation;
using FluentValidation;

namespace AcademyPlatform.Modules.Billing.Features.ReversePayment;

public sealed class ReversePaymentValidator : AbstractValidator<ReversePaymentRequest>
{
    public ReversePaymentValidator() => RuleFor(x => x.Reason).NotEmpty().MaximumLength(500).WithoutControlCharacters();
}
