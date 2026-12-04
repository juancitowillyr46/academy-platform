using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.ChangeGuardianLink;

public sealed record ChangeGuardianLinkResponse(Guid PlayerId, Guid GuardianId, Relationship Relationship, bool IsPrimary, bool ReceivesNotifications);
