using AcademyPlatform.Modules.Tenancy.Contracts;
using FluentValidation;

namespace AcademyPlatform.Modules.People.Features.UpdatePlayer;

public sealed class UpdatePlayerValidator : AbstractValidator<UpdatePlayerRequest>
{
    public UpdatePlayerValidator(IAcademyClock clock)
    {
        // At least one field (HU-02.19, HU-02.05, HU-02.20); without any, the error names the status, as before HU-02.19.
        RuleFor(x => x.Status).Cascade(CascadeMode.Stop)
            .NotNull().When(x => x is { JoinedAt: null, PrimaryPosition: null, OtherPositions: null, DominantFoot: null, LeagueCardNumber: null })
            .WithMessage("Envía al menos un dato del jugador.")
            .IsInEnum();
        RuleFor(x => x.JoinedAt)
            .MustAsync(async (date, ct) => date <= await clock.TodayAsync(ct)).WithMessage("La fecha de ingreso no puede ser futura.")
            .When(x => x.JoinedAt is not null);

        // Positions (HU-02.05): the two go together; one primary, the others without repeats and without the primary.
        RuleFor(x => x.PrimaryPosition).IsInEnum();
        RuleFor(x => x.PrimaryPosition).NotNull().When(x => x.OtherPositions is { Count: > 0 })
            .WithMessage("Elige la posición principal antes de las otras.");
        RuleFor(x => x.OtherPositions).NotNull().When(x => x.PrimaryPosition is not null)
            .WithMessage("primaryPosition y otherPositions van juntas.");
        RuleForEach(x => x.OtherPositions).IsInEnum();
        RuleFor(x => x.OtherPositions)
            .Must(others => others!.Distinct().Count() == others!.Count).WithMessage("Una posición está repetida.")
            .Must((x, others) => x.PrimaryPosition is null || !others!.Contains(x.PrimaryPosition.Value)).WithMessage("La posición principal no va entre las otras.")
            .When(x => x.OtherPositions is not null);

        RuleFor(x => x.DominantFoot).IsInEnum();
        RuleFor(x => x.LeagueCardNumber).Matches("^[A-Za-z0-9]{1,20}\\z").WithMessage("El carné tiene de 1 a 20 letras o números, sin espacios.")
            .When(x => x.LeagueCardNumber is not null);
    }
}
