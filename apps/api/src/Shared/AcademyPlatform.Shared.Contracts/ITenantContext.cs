namespace AcademyPlatform.Shared.Contracts;

/// <summary>Academy of the request, validated by the route filter (B3). Every value is <c>null</c> outside an academy route.</summary>
public interface ITenantContext
{
    public Guid? TenantId { get; }

    public Guid? MemberId { get; }

    /// <summary>Membership role code (<c>OWNER</c>, <c>ADMIN</c>, <c>STAFF</c>, <c>VIEWER</c>).</summary>
    public string? Role { get; }
}
