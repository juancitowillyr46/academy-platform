namespace AcademyPlatform.Modules.Tenancy.Features.SendOwnerInvitation;

public sealed record SendOwnerInvitationResponse(Guid Id, string Email, DateTimeOffset ExpiresAt);
