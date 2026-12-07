using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.SearchGuardians;

/// <summary>Document and phone are <c>null</c> for VIEWER. <see cref="PlayersCount"/>: players in the guardian's charge (HU-02.14).</summary>
public sealed record GuardianListItem(Guid Id, string FullName, DocumentType? DocumentType, string? DocumentNumber, string? Phone, int PlayersCount);
