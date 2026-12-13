using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.RegisterPlayer;

public sealed record RegisterPlayerResponse(Guid PlayerId, Guid GuardianId, Relationship Relationship, bool IsPrimary, Guid EnrollmentId);
