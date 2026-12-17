using Microsoft.AspNetCore.Mvc;

namespace AcademyPlatform.Modules.People.Features.CheckGuardianPhone;

public sealed record CheckGuardianPhoneRequest
{
    [FromQuery(Name = "phone")]
    public string? Phone { get; init; }

    [FromQuery(Name = "exceptPersonId")]
    public Guid? ExceptPersonId { get; init; }
}
