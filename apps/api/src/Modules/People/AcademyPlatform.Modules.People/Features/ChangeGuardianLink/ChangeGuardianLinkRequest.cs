using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.ChangeGuardianLink;

/// <summary>Only what is sent changes. <c>isPrimary</c> can only be <c>true</c>: another guardian is chosen instead of leaving none.</summary>
public sealed record ChangeGuardianLinkRequest(bool? IsPrimary, Relationship? Relationship, bool? ReceivesNotifications);
