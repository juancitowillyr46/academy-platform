using AcademyPlatform.Shared.Contracts;

namespace AcademyPlatform.Modules.People.Features;

/// <summary>Documents and phones: every role but VIEWER; without a role, hidden (HU-02.08).</summary>
internal static class PrivateData
{
    public static bool IsVisible(ITenantContext tenant) => tenant.Role is "OWNER" or "ADMIN" or "STAFF";
}
