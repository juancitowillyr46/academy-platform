namespace AcademyPlatform.Modules.People.Features.RevokeConsent;

public sealed record RevokeConsentResponse(Guid Id, DateTimeOffset RevokedAt);
