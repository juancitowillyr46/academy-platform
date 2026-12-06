namespace AcademyPlatform.Modules.Tenancy.Features.RevokeInvitation;

public sealed record RevokeInvitationResponse(Guid Id, DateTimeOffset RevokedAt);
