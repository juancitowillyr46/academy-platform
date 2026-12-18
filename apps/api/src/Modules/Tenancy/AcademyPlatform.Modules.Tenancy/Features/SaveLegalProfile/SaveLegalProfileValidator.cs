using AcademyPlatform.Modules.Tenancy.Domain;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Validation;
using FluentValidation;

namespace AcademyPlatform.Modules.Tenancy.Features.SaveLegalProfile;

public sealed class SaveLegalProfileValidator : AbstractValidator<SaveLegalProfileRequest>
{
    private const string TaxIdFormat = "^[0-9]{5,10}\\z";

    public SaveLegalProfileValidator()
    {
        RuleFor(x => x.LegalName).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(200)
            .WithoutControlCharacters().WithMessage("La razón social no es válida.");
        RuleFor(x => x.TaxIdType).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
        RuleFor(x => x.TaxId).Cascade(CascadeMode.Stop).NotEmpty()
            .Matches(TaxIdFormat).WithMessage("El número debe tener de 5 a 10 dígitos.");
        RuleFor(x => x.TaxIdDv).Empty().WithMessage("Una cédula no lleva dígito de verificación.")
            .When(x => x.TaxIdType == TaxIdType.Cc);
        RuleFor(x => x.TaxIdDv).NotEmpty().When(x => x.TaxIdType == TaxIdType.Nit);
        RuleFor(x => x.TaxIdDv).Must((x, dv) => dv == TaxIdCheckDigit.Compute(x.TaxId).ToString())
            .WithMessage("El dígito de verificación no corresponde al NIT.")
            .When(x => x.TaxIdType == TaxIdType.Nit && !string.IsNullOrEmpty(x.TaxIdDv) && IsTaxId(x.TaxId));
        RuleFor(x => x.TaxRegime).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
        RuleFor(x => x.Address).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(200)
            .WithoutControlCharacters().WithMessage("La dirección no es válida.");
        RuleFor(x => x.CityCode).Cascade(CascadeMode.Stop).NotEmpty()
            .Matches("^[0-9]{5}\\z").WithMessage("El municipio es un código DANE de 5 dígitos.")
            .Must(Municipalities.Exists).WithMessage("El municipio no existe en la lista del DANE.");
        RuleFor(x => x.Phone).Matches("^\\+[0-9]{8,15}\\z").WithMessage("El teléfono empieza con + y tiene de 8 a 15 dígitos.");
        RuleFor(x => x.Email).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(254).EmailAddress()
            .Matches("^[!-~]+\\z").WithMessage("El correo no es válido.");
    }

    private static bool IsTaxId(string? value) => value is { Length: >= 5 and <= 10 } && value.All(char.IsAsciiDigit);
}
