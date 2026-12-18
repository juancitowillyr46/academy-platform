using AcademyPlatform.Shared.Infrastructure.Validation;
using FluentValidation;

namespace AcademyPlatform.Modules.Billing.Features.RemoveCharges;

public sealed class RemoveChargesValidator : AbstractValidator<RemoveChargesRequest>
{
    public RemoveChargesValidator() =>
        RuleFor(x => x.Reason).NotEmpty().WithMessage("Escribe el motivo.")
            .MaximumLength(200).WithMessage("El motivo admite hasta 200 caracteres.")
            .WithoutControlCharacters();
}
