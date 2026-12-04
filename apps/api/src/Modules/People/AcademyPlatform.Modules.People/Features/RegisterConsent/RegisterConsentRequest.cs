using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.RegisterConsent;

public sealed record RegisterConsentRequest(
    Guid? SubjectPersonId, Guid? GrantedByPersonId, ConsentPurpose? Purpose, string PolicyVersion, ConsentChannel? Channel);
