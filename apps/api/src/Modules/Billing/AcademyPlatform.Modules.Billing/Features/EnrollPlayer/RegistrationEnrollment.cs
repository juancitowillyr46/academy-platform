using AcademyPlatform.Modules.Billing.Contracts;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using FluentValidation;
using FluentValidation.Results;

namespace AcademyPlatform.Modules.Billing.Features.EnrollPlayer;

/// <summary>HU-04.11: enrolling as part of registering, with the rules of <c>POST /enrollments</c>.</summary>
internal sealed class RegistrationEnrollment(AppDbContext db, EnrollPlayerHandler handler, IValidator<EnrollPlayerRequest> validator) : IEnrollPlayer
{
    private const short DefaultBillingDay = 5;

    public async Task<Result<Guid>> EnrollAsync(Guid playerId, EnrollmentChoice? choice, DateOnly joinedAt, DateOnly today, CancellationToken ct)
    {
        if (choice is null)
        {
            // The joined date may be older than the range a new enrollment accepts.
            var bare = new Enrollment { Id = Guid.CreateVersion7(), PlayerId = playerId, BillingDay = DefaultBillingDay, StartDate = joinedAt };
            db.Add(bare);
            await db.SaveChangesAsync(ct);
            return bare.Id;
        }

        var request = new EnrollPlayerRequest(
            playerId, choice.PackageId, choice.ConceptIds?.Select(id => new ChosenConceptRequest(id)).ToList(), choice.BillingDay, choice.StartDate);
        ValidationResult validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            ValidationFailure first = validation.Errors[0];
            return EnrollmentErrors.Invalid(char.ToLowerInvariant(first.PropertyName[0]) + first.PropertyName[1..], first.ErrorMessage);
        }

        Result<Enrollment> enrolled = await handler.EnrollAsync(request, today, ct);
        return enrolled.IsSuccess ? enrolled.Value.Id : enrolled.Error;
    }
}
