namespace AcademyPlatform.Shared.Contracts;

/// <summary>An account to create already confirmed: the email comes from an invitation, never from the request.</summary>
public sealed record NewUserAccount(string Email, string Password, string FullName, string? Phone)
{
    public override string ToString() => TextWithoutPassword();

    private string TextWithoutPassword() => $"NewUserAccount {{ Email = {Email} }}";
}
