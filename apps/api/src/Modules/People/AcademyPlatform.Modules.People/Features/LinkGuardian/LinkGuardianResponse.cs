using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.LinkGuardian;

public sealed record LinkGuardianResponse(Guid PlayerId, Guid GuardianId, Relationship Relationship, bool IsPrimary, bool ReceivesNotifications);
