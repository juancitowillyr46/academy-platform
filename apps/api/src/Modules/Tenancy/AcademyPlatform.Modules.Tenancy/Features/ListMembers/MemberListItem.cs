using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Features.ListMembers;

/// <summary><paramref name="FullName"/> is null when the user has no profile yet.</summary>
public sealed record MemberListItem(Guid Id, string? FullName, string? Email, MemberRole Role, MemberStatus Status, DateTimeOffset JoinedAt);
