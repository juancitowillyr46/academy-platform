namespace AcademyPlatform.Modules.Platform.Contracts;

/// <summary>Authorization policies that other modules apply to their platform endpoints.</summary>
public static class PlatformPolicies
{
    /// <summary>The user is in <c>platform_admins</c>; otherwise 403 <c>INSUFFICIENT_ROLE</c> (401 without a session), before the body is read.</summary>
    public const string PlatformAdmin = "PlatformAdmin";
}
