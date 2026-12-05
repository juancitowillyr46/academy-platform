using AcademyPlatform.Modules.Tenancy.Domain;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Tenancy.Features.PreviewInvitation;

/// <summary>Reads the invitation with the function <c>preview_invitation</c>: with no session or academy, RLS hides it from EF. Read only.</summary>
public sealed class PreviewInvitationHandler(AppDbContext db)
{
    private static readonly Error Expired = new("INVITATION_EXPIRED", "Invitación no disponible", "La invitación venció, ya se usó o no existe.", StatusCodes.Status410Gone);
    private static readonly Error Suspended = new("TENANT_SUSPENDED", "Academia suspendida", "La academia está suspendida.", StatusCodes.Status403Forbidden);

    public async Task<Result<PreviewInvitationResponse>> Handle(string token, CancellationToken ct)
    {
        string hash = InvitationToken.HashOf(token);
        Preview preview = (await db.Database
            .SqlQuery<Preview>($"select result, academy_name, primary_color, role, email, has_account from public.preview_invitation({hash})")
            .ToListAsync(ct))[0];

        return preview.Result switch
        {
            "VALID" => new PreviewInvitationResponse(preview.AcademyName!, preview.PrimaryColor, ToRole(preview.Role!), preview.Email!, preview.HasAccount!.Value),
            "TENANT_SUSPENDED" => Suspended,
            "INVITATION_EXPIRED" => Expired,
            _ => throw new InvalidOperationException($"Unexpected preview_invitation result: {preview.Result}."),
        };
    }

    private static MemberRole ToRole(string code) => Enum.GetValues<MemberRole>().Single(r => UpperSnake.ToCode(r.ToString()) == code);

    internal sealed record Preview(string Result, string? AcademyName, string? PrimaryColor, string? Role, string? Email, bool? HasAccount);
}
