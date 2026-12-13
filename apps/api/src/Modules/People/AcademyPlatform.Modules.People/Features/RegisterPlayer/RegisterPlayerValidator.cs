using AcademyPlatform.Modules.People.Domain;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using FluentValidation;

namespace AcademyPlatform.Modules.People.Features.RegisterPlayer;

public sealed class RegisterPlayerValidator : AbstractValidator<RegisterPlayerRequest>
{
    private const string NoControlCharacters = "^\\P{Cc}*\\z";
    private const string DocumentFormat = "^[A-Za-z0-9]{3,20}\\z";
    private const string PhoneFormat = "^\\+[0-9]{8,15}\\z";
    private const string EmailFormat = "^[!-~]+\\z";
    private const string InvalidText = "El texto no es válido.";
    private const string InvalidPhone = "El celular empieza con + y tiene de 8 a 15 dígitos.";
    private const string InvalidEmail = "El correo no es válido.";
    private const string InvalidDocument = "El documento tiene de 3 a 20 letras o números, sin puntos ni espacios.";

    private static readonly DateOnly Oldest = new(1900, 1, 1);

    public RegisterPlayerValidator(IAcademyClock clock)
    {
        RuleFor(x => x.Relationship).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
        RuleFor(x => x.Player).NotNull();
        When(x => x.Player is not null, () => PlayerRules(clock));

        RuleFor(x => x.Guardian).NotNull().WithMessage("El acudiente es obligatorio.")
            .When(x => x.Relationship is not null and not Relationship.Self);
        RuleFor(x => x.Guardian).Null().WithMessage("Un jugador que es su propio acudiente no lleva otro acudiente.")
            .When(x => x.Relationship == Relationship.Self);
        When(x => x.Guardian is { ExistingGuardianId: null } && x.Relationship != Relationship.Self, NewGuardianRules);
        When(x => x.Guardian is { ExistingGuardianId: not null }, () =>
            RuleFor(x => x.Guardian!.ExistingGuardianId)
                .Must((x, _) => x.Guardian is { FirstName: null, LastName: null, DocumentType: null, DocumentNumber: null, Email: null })
                .WithMessage("Con un acudiente existente solo se envía el celular."));

        // Whether a phone is required depends on what is saved: the handler decides (HU-02.23). Here, only its format.
        RuleFor(x => x.Guardian!.Phone).Matches(PhoneFormat).WithMessage(InvalidPhone).When(x => x.Guardian?.Phone is not null);
    }

    private void PlayerRules(IAcademyClock clock)
    {
        RuleFor(x => x.Player.FirstName).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).Matches(NoControlCharacters).WithMessage(InvalidText);
        RuleFor(x => x.Player.LastName).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).Matches(NoControlCharacters).WithMessage(InvalidText);
        RuleFor(x => x.Player.DocumentType).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
        RuleFor(x => x.Player.DocumentNumber).Cascade(CascadeMode.Stop).NotEmpty().Matches(DocumentFormat).WithMessage(InvalidDocument);
        RuleFor(x => x.Player.BirthDate).Cascade(CascadeMode.Stop).NotNull().GreaterThanOrEqualTo(Oldest)
            .MustAsync(async (date, ct) => date <= await clock.TodayAsync(ct)).WithMessage("La fecha de nacimiento no puede ser futura.");
        RuleFor(x => x.Relationship)
            .MustAsync(async (x, _, ct) => Age.IsAdult(x.Player.BirthDate!.Value, await clock.TodayAsync(ct)))
            .WithMessage("Solo un adulto puede ser su propio acudiente.")
            .When(x => x.Relationship == Relationship.Self && x.Player.BirthDate is not null);
        OptionalPlayerRules(clock);
    }

    // The same rules as PATCH /players and PATCH /people (HU-02.23).
    private void OptionalPlayerRules(IAcademyClock clock)
    {
        RuleFor(x => x.Player.Gender).IsInEnum();
        RuleFor(x => x.Player.JoinedAt)
            .MustAsync(async (date, ct) => date <= await clock.TodayAsync(ct)).WithMessage("La fecha de ingreso no puede ser futura.")
            .When(x => x.Player.JoinedAt is not null);
        RuleFor(x => x.Player.Phone).Matches(PhoneFormat).WithMessage(InvalidPhone).When(x => x.Player.Phone is not null);
        RuleFor(x => x.Player.Email).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(254).EmailAddress()
            .Matches(EmailFormat).WithMessage(InvalidEmail)
            .When(x => x.Player.Email is not null);
        RuleFor(x => x.Player.PrimaryPosition).IsInEnum();
        RuleFor(x => x.Player.PrimaryPosition).NotNull().When(x => x.Player.OtherPositions is { Count: > 0 })
            .WithMessage("Elige la posición principal antes de las otras.");
        RuleForEach(x => x.Player.OtherPositions).IsInEnum();
        RuleFor(x => x.Player.OtherPositions)
            .Must(others => others!.Distinct().Count() == others!.Count).WithMessage("Una posición está repetida.")
            .Must((x, others) => x.Player.PrimaryPosition is null || !others!.Contains(x.Player.PrimaryPosition.Value)).WithMessage("La posición principal no va entre las otras.")
            .When(x => x.Player.OtherPositions is not null);
        RuleFor(x => x.Player.DominantFoot).IsInEnum();
        RuleFor(x => x.Player.LeagueCardNumber).Matches("^[A-Za-z0-9]{1,20}\\z").WithMessage("El carné tiene de 1 a 20 letras o números, sin espacios.")
            .When(x => x.Player.LeagueCardNumber is not null);
    }

    private void NewGuardianRules()
    {
        RuleFor(x => x.Guardian!.FirstName).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).Matches(NoControlCharacters).WithMessage(InvalidText);
        RuleFor(x => x.Guardian!.LastName).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).Matches(NoControlCharacters).WithMessage(InvalidText);
        RuleFor(x => x.Guardian!.DocumentType).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
        RuleFor(x => x.Guardian!.DocumentNumber).Cascade(CascadeMode.Stop).NotEmpty().Matches(DocumentFormat).WithMessage(InvalidDocument)
            .Must((x, number) => !IsPlayer(x, number)).WithMessage("El jugador y el acudiente no pueden ser la misma persona.");
        RuleFor(x => x.Guardian!.Email).Cascade(CascadeMode.Stop).MaximumLength(254).EmailAddress()
            .Matches(EmailFormat).WithMessage(InvalidEmail);
    }

    private static bool IsPlayer(RegisterPlayerRequest request, string? number) =>
        request.Player is { } player && player.DocumentType == request.Guardian!.DocumentType
        && string.Equals(player.DocumentNumber, number, StringComparison.OrdinalIgnoreCase);
}
