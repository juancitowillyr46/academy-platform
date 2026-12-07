using AcademyPlatform.Modules.Tenancy.Contracts;
using FluentValidation;

namespace AcademyPlatform.Modules.People.Features.CorrectPerson;

/// <summary>The same formats as HU-02.01; a field that is sent cannot be empty.</summary>
public sealed class CorrectPersonValidator : AbstractValidator<CorrectPersonRequest>
{
    private const string NoControlCharacters = "^\\P{Cc}*\\z";
    private const string InvalidText = "El texto no es válido.";

    private static readonly DateOnly Oldest = new(1900, 1, 1);

    public CorrectPersonValidator(IAcademyClock clock)
    {
        RuleFor(x => x.FirstName).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).Matches(NoControlCharacters).WithMessage(InvalidText)
            .When(x => x.FirstName is not null);
        RuleFor(x => x.LastName).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).Matches(NoControlCharacters).WithMessage(InvalidText)
            .When(x => x.LastName is not null);
        RuleFor(x => x.DocumentType).IsInEnum();
        RuleFor(x => x.DocumentNumber).Cascade(CascadeMode.Stop).NotEmpty()
            .Matches("^[A-Za-z0-9]{3,20}\\z").WithMessage("El documento tiene de 3 a 20 letras o números, sin puntos ni espacios.")
            .When(x => x.DocumentNumber is not null);
        RuleFor(x => x.BirthDate).Cascade(CascadeMode.Stop).GreaterThanOrEqualTo(Oldest)
            .MustAsync(async (date, ct) => date <= await clock.TodayAsync(ct)).WithMessage("La fecha de nacimiento no puede ser futura.")
            .When(x => x.BirthDate is not null);
        RuleFor(x => x.Phone).Cascade(CascadeMode.Stop).NotEmpty()
            .Matches("^\\+[0-9]{8,15}\\z").WithMessage("El celular empieza con + y tiene de 8 a 15 dígitos.")
            .When(x => x.Phone is not null);
        RuleFor(x => x.Email).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(254).EmailAddress()
            .Matches("^[!-~]+\\z").WithMessage("El correo no es válido.")
            .When(x => x.Email is not null);
        RuleFor(x => x.Gender).IsInEnum();
        RuleFor(x => x).Must(x => x is not { FirstName: null, LastName: null, DocumentType: null, DocumentNumber: null, BirthDate: null, Phone: null, Email: null, Gender: null })
            .OverridePropertyName("body").WithMessage("Envía al menos un dato para corregir.");
    }
}
