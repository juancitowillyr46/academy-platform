using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Features.ChangeMemberStatus;

public sealed record ChangeMemberStatusRequest(MemberStatus? Status);
