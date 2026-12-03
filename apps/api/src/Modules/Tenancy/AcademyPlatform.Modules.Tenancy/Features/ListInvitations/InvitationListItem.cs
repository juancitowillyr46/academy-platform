using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Features.ListInvitations;

public sealed record InvitationListItem(Guid Id, string Email, InvitationRole Role, DateTimeOffset ExpiresAt);
