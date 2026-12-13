using FluentValidation;

namespace AcademyPlatform.Modules.Billing.Features.EnrollPlayer;

public sealed class EnrollPlayerValidator : AbstractValidator<EnrollPlayerRequest>
{
    public EnrollPlayerValidator()
    {
        RuleFor(x => x.PlayerId).NotEmpty().WithMessage("Indica el jugador.");
        Include(new ChargeChoiceValidator<EnrollPlayerRequest>());
    }
}
