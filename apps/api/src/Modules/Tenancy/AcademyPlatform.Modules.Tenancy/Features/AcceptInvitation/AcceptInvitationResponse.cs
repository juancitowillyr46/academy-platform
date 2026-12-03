using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Features.AcceptInvitation;

public sealed record AcceptInvitationResponse(Guid TenantId, string Name, MemberRole Role);
