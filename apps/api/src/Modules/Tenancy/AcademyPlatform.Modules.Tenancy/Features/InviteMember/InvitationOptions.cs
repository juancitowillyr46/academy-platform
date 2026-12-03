using System.ComponentModel.DataAnnotations;

namespace AcademyPlatform.Modules.Tenancy.Features.InviteMember;

/// <summary><c>Invitations</c> section.</summary>
public sealed class InvitationOptions
{
    public const string SectionName = "Invitations";

    /// <summary>Base of the emailed link; the token is appended as the last segment.</summary>
    [Required, Url]
    public string AcceptUrl { get; init; } = string.Empty;
}
