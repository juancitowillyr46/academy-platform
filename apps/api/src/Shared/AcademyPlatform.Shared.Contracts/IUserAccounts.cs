namespace AcademyPlatform.Shared.Contracts;

/// <summary>Accounts port (ADR 0033): only joining with an invitation creates accounts; modules do not know the provider.</summary>
public interface IUserAccounts
{
    /// <summary>Creates the account already confirmed. Returns false if the email already has an account.</summary>
    public Task<bool> TryCreateConfirmedAsync(NewUserAccount account, CancellationToken ct);
}
