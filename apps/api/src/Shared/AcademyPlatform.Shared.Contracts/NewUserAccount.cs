namespace AcademyPlatform.Shared.Contracts;

/// <summary>An account to create already confirmed: the email comes from an invitation, never from the request.</summary>
public sealed record NewUserAccount(string Email, string Password, string FullName, string? Phone)
{
    // The password must never reach logs or exception messages.
    public override string ToString() => $"NewUserAccount {{ Email = {Email} }}";
}
