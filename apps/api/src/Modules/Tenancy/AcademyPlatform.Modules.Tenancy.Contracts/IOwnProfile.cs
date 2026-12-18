namespace AcademyPlatform.Modules.Tenancy.Contracts;

/// <summary>The profile of the user of the request, which any member may read (HU-05.01: who registered a payment).</summary>
public interface IOwnProfile
{
    /// <summary><c>null</c> if the user has no profile or no name in it.</summary>
    public Task<string?> FullNameAsync(CancellationToken ct);
}
