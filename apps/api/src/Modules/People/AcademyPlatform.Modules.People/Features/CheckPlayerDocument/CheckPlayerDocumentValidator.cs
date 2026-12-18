using AcademyPlatform.Modules.People.Persistence;
using FluentValidation;

namespace AcademyPlatform.Modules.People.Features.CheckPlayerDocument;

public sealed class CheckPlayerDocumentValidator : AbstractValidator<CheckPlayerDocumentRequest>
{
    public CheckPlayerDocumentValidator()
    {
        RuleFor(x => x.DocumentType).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Elige un tipo de documento.")
            .Must(type => type is not null && PersonQueries.TypeByCode.ContainsKey(type))
            .WithMessage("Elige un tipo de documento válido.");
        RuleFor(x => x.DocumentNumber).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Escribe el número de documento.")
            .Must(number => !PersonSearch.IsInvalid(number))
            .WithMessage("Escribe un número de documento válido.");
    }
}
