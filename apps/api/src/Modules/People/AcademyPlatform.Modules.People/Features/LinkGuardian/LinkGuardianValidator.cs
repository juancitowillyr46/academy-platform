using AcademyPlatform.Modules.People.Persistence;
using FluentValidation;

namespace AcademyPlatform.Modules.People.Features.LinkGuardian;

public sealed class LinkGuardianValidator : AbstractValidator<LinkGuardianRequest>
{
    private const string NoControlCharacters = "^\\P{Cc}*\\z";
    private const string InvalidText = "El texto no es válido.";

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
        RuleFor(x => x.FirstName).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).Matches(NoControlCharacters).WithMessage(InvalidText);
        RuleFor(x => x.LastName).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).Matches(NoControlCharacters).WithMessage(InvalidText);
        RuleFor(x => x.DocumentType).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
        RuleFor(x => x.DocumentNumber).Cascade(CascadeMode.Stop).NotEmpty()
            .Matches("^[A-Za-z0-9]{3,20}\\z").WithMessage("El documento tiene de 3 a 20 letras o números, sin puntos ni espacios.");
        // The phone is needed only to receive the payment notices (HU-02.13); when sent, it is always checked.
        RuleFor(x => x.Phone).NotEmpty().When(x => x.ReceivesNotifications != false);
        RuleFor(x => x.Phone).Matches("^\\+[0-9]{8,15}\\z").WithMessage("El celular empieza con + y tiene de 8 a 15 dígitos.").When(x => x.Phone is not null);
        RuleFor(x => x.Email).Cascade(CascadeMode.Stop).MaximumLength(254).EmailAddress()
            .Matches("^[!-~]+\\z").WithMessage("El correo no es válido.");
    }
}
