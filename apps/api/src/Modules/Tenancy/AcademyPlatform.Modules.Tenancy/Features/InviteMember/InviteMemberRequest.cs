using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Features.InviteMember;

public sealed record InviteMemberRequest(string Email, InvitationRole? Role);
