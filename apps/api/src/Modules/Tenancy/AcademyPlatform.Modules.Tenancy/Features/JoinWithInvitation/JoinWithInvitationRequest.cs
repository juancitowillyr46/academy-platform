namespace AcademyPlatform.Modules.Tenancy.Features.JoinWithInvitation;

/// <summary>No email: the account always gets the invitation's email.</summary>
public sealed record JoinWithInvitationRequest(string FullName, string Password, string? Phone = null);
