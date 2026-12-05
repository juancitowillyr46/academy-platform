using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Features.PreviewInvitation;

public sealed record PreviewInvitationResponse(string AcademyName, string? PrimaryColor, MemberRole Role, string Email, bool HasAccount);
