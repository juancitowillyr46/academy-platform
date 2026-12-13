using FluentValidation;

namespace AcademyPlatform.Modules.Billing.Features.AssignCharges;

public sealed class AssignChargesValidator : AbstractValidator<AssignChargesRequest>
{
    public AssignChargesValidator()
    {
        Include(new ChargeChoiceValidator<AssignChargesRequest>());
        RuleFor(x => x.Items).NotEmpty().When(x => x.PackageId is null).WithMessage("Elige un paquete o al menos un concepto.");
    }
}
