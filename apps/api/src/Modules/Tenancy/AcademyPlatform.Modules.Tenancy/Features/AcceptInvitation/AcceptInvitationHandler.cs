using System.Diagnostics;
using AcademyPlatform.Modules.Tenancy.Domain;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Tenancy.Features.AcceptInvitation;

/// <summary>Accepts with the function <c>accept_invitation</c>: with no academy in the route, RLS hides the invitation from EF.</summary>
public sealed class AcceptInvitationHandler(AppDbContext db)
{
    private static readonly Error Expired = new("INVITATION_EXPIRED", "Invitación no disponible", "La invitación venció, ya se usó o no existe.", StatusCodes.Status410Gone);
    private static readonly Error EmailNotConfirmed = new("EMAIL_NOT_CONFIRMED", "Correo sin confirmar", "Confirma tu correo antes de aceptar la invitación.", StatusCodes.Status403Forbidden);
    private static readonly Error EmailMismatch = new("INVITATION_EMAIL_MISMATCH", "Correo distinto", "La invitación es para otro correo.", StatusCodes.Status403Forbidden);
    private static readonly Error Suspended = new("TENANT_SUSPENDED", "Academia suspendida", "La academia está suspendida.", StatusCodes.Status403Forbidden);
    private static readonly Error AlreadyMember = new("ALREADY_MEMBER", "Ya es miembro", "Ya eres miembro de la academia.", StatusCodes.Status409Conflict);
    private static readonly Error MemberDisabled = new("MEMBER_DISABLED", "Miembro deshabilitado", "Tu acceso a la academia está deshabilitado. Pide que lo reactiven.", StatusCodes.Status409Conflict);

    public async Task<Result<AcceptInvitationResponse>> Handle(string token, CancellationToken ct)
    {
        string hash = InvitationToken.HashOf(token);
        string? requestId = Activity.Current?.Id;
        Acceptance acceptance = (await db.Database
            .SqlQuery<Acceptance>($"select result, tenant_id, name, role from public.accept_invitation({hash}, {Guid.CreateVersion7()}, {requestId})")
            .ToListAsync(ct))[0];

        return acceptance.Result switch
        {
            "ACCEPTED" => new AcceptInvitationResponse(acceptance.TenantId!.Value, acceptance.Name!, ToRole(acceptance.Role!)),
            "EMAIL_NOT_CONFIRMED" => EmailNotConfirmed,
            "INVITATION_EMAIL_MISMATCH" => EmailMismatch,
            "TENANT_SUSPENDED" => Suspended,
            "ALREADY_MEMBER" => AlreadyMember,
            "MEMBER_DISABLED" => MemberDisabled,
            "INVITATION_EXPIRED" => Expired,
            _ => throw new InvalidOperationException($"Unexpected accept_invitation result: {acceptance.Result}."),
        };
    }

    private static MemberRole ToRole(string code) => Enum.GetValues<MemberRole>().Single(r => UpperSnake.ToCode(r.ToString()) == code);

    internal sealed record Acceptance(string Result, Guid? TenantId, string? Name, string? Role);
}
