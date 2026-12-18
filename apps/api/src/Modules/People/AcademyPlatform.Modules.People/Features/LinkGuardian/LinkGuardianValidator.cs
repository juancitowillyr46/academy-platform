using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Validation;
using FluentValidation;

namespace AcademyPlatform.Modules.People.Features.LinkGuardian;

public sealed class LinkGuardianValidator : AbstractValidator<LinkGuardianRequest>
{
    public LinkGuardianValidator()
    {
        RuleFor(x => x.Relationship).Cascade(CascadeMode.Stop).NotNull().IsInEnum()
            .NotEqual(Relationship.Self).WithMessage("Un acudiente adicional debe ser otra persona.");
        RuleFor(x => x.ExistingGuardianId)
            .Must((x, _) => x is { FirstName: null, LastName: null, DocumentType: null, DocumentNumber: null, Phone: null, Email: null })
            .WithMessage("Con un acudiente existente no se envían sus datos.")
            .When(x => x.ExistingGuardianId is not null);
        When(x => x.ExistingGuardianId is null, NewGuardianRules);
    }

    private void NewGuardianRules()
    {
        RuleFor(x => x.FirstName).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).WithoutControlCharacters();
        RuleFor(x => x.LastName).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).WithoutControlCharacters();
        RuleFor(x => x.DocumentType).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
        RuleFor(x => x.DocumentNumber).Cascade(CascadeMode.Stop).NotEmpty()
            .Matches("^[A-Za-z0-9]{3,20}\\z").WithMessage("El documento tiene de 3 a 20 letras o números, sin puntos ni espacios.");
        RuleFor(x => x.Phone).Matches("^\\+[0-9]{8,15}\\z").WithMessage("El celular empieza con + y tiene de 8 a 15 dígitos.").When(x => x.Phone is not null);
        RuleFor(x => x.Email).Cascade(CascadeMode.Stop).MaximumLength(254).EmailAddress()
            .Matches("^[!-~]+\\z").WithMessage("El correo no es válido.");
    }
}
