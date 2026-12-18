using Microsoft.AspNetCore.Mvc;

namespace AcademyPlatform.Modules.People.Features.CheckPlayerDocument;

public sealed record CheckPlayerDocumentRequest
{
    [FromQuery(Name = "documentType")]
    public string? DocumentType { get; init; }

    [FromQuery(Name = "documentNumber")]
    public string? DocumentNumber { get; init; }

    [FromQuery(Name = "exceptPlayerId")]
    public Guid? ExceptPlayerId { get; init; }
}
