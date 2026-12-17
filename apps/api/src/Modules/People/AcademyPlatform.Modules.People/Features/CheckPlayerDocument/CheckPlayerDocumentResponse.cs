using AcademyPlatform.Modules.People.Persistence;

namespace AcademyPlatform.Modules.People.Features.CheckPlayerDocument;

public sealed record CheckPlayerDocumentResponse(bool InUse, DocumentType? OtherType);
