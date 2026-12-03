using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Features.ChangeMemberStatus;

public sealed record ChangeMemberStatusResponse(Guid Id, MemberStatus Status);
