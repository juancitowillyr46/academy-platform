using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features;

/// <summary>A consent, as registered and listed.</summary>
public sealed record ConsentResponse(
    Guid Id,
    Guid SubjectPersonId,
    Guid GrantedByPersonId,
    ConsentPurpose Purpose,
    string PolicyVersion,
    ConsentChannel Channel,
    DateTimeOffset GrantedAt,
    DateTimeOffset? RevokedAt);
