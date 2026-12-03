using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Features.InviteMember;

public sealed record InviteMemberResponse(Guid Id, string Email, InvitationRole Role, DateTimeOffset ExpiresAt);
