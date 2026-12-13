using FluentValidation;

namespace AcademyPlatform.Modules.Billing.Features;

/// <summary>A concept chosen one by one; its price is always the list price.</summary>
public sealed record ChosenConceptRequest(Guid? ConceptId);

/// <summary>What an enrollment charges and from when: a package or loose concepts.</summary>
public interface IChargeChoice
{
    public Guid? PackageId { get; }

    public IReadOnlyList<ChosenConceptRequest>? Items { get; }

    public int? BillingDay { get; }

    public DateOnly? StartDate { get; }
}

/// <summary>Shape rules shared by enrolling and assigning charges.</summary>
internal sealed class ChargeChoiceValidator<T> : AbstractValidator<T>
    where T : IChargeChoice
{
    public ChargeChoiceValidator()
    {
        RuleFor(x => x.BillingDay).NotNull().WithMessage("Indica el día de cobro.").InclusiveBetween(1, 28).WithMessage("El día de cobro va de 1 a 28.");
        RuleFor(x => x.StartDate).NotNull().WithMessage("Indica la fecha de inicio.");
        RuleFor(x => x.Items).Cascade(CascadeMode.Stop)
            .Must((request, items) => items is null || items.Count == 0 || request.PackageId is null).WithMessage("Elige un paquete o conceptos, no ambos.")
            .Must(items => items is null || items.All(i => i?.ConceptId is not null)).WithMessage("El concepto no es válido.")
            .Must(items => items is null || items.Select(i => i.ConceptId).Distinct().Count() == items.Count).WithMessage("No repitas conceptos.");
    }
}
