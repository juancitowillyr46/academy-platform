using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features;

public sealed record ConsentResponse(
    Guid Id,
    Guid SubjectPersonId,
    Guid GrantedByPersonId,
    ConsentPurpose Purpose,
    string PolicyVersion,
    ConsentChannel Channel,
    DateTimeOffset GrantedAt,
    DateTimeOffset? RevokedAt);
