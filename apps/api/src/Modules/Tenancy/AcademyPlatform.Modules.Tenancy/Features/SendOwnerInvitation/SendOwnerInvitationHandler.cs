using System.Diagnostics;
using AcademyPlatform.Modules.Tenancy.Domain;
using AcademyPlatform.Modules.Tenancy.Features.InviteMember;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Options;

namespace AcademyPlatform.Modules.Tenancy.Features.SendOwnerInvitation;

/// <summary>Renews the OWNER invitation with <c>renew_owner_invitation</c>: the admin is not a member, so RLS hides it from EF.</summary>
public sealed class SendOwnerInvitationHandler(AppDbContext db, IEmailSender emails, IOptions<InvitationOptions> options)
{
    private static readonly Error NotAdmin = new("INSUFFICIENT_ROLE", "Permiso insuficiente", "No tienes permiso para esta acción.", StatusCodes.Status403Forbidden);
    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El recurso solicitado no existe.", StatusCodes.Status404NotFound);
    private static readonly Error Suspended = new("TENANT_SUSPENDED", "Academia suspendida", "La academia está suspendida.", StatusCodes.Status403Forbidden);
    private static readonly Error NoPending = new("NO_PENDING_INVITATION", "Sin invitación pendiente", "La academia no tiene una invitación de owner pendiente.", StatusCodes.Status409Conflict);
    private static readonly Error EmailNotSent = new("EMAIL_NOT_SENT", "Correo no enviado", "No se pudo enviar el correo. Intenta de nuevo más tarde.", StatusCodes.Status503ServiceUnavailable);

    public Task<Result<SendOwnerInvitationResponse>> Handle(Guid tenantId, CancellationToken ct) => RenewOnlyIfEmailIsSentAsync(tenantId, ct);

    private async Task<Result<SendOwnerInvitationResponse>> RenewOnlyIfEmailIsSentAsync(Guid tenantId, CancellationToken ct)
    {
        var token = InvitationToken.Create();
        string? requestId = Activity.Current?.Id;

        await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(ct);
        Renewal renewal = (await db.Database
            .SqlQuery<Renewal>($"""
                select result, invitation_id, email, tenant_name, expires_at
                from public.renew_owner_invitation({tenantId}, {token.Hash}, {requestId})
                """)
            .ToListAsync(ct))[0];
        switch (renewal.Result)
        {
            case "NOT_PLATFORM_ADMIN":
                return NotAdmin;
            case "TENANT_NOT_FOUND":
                return NotFound;
            case "TENANT_SUSPENDED":
                return Suspended;
            case "NO_PENDING_INVITATION":
                return NoPending;
        }

        try
        {
            await emails.SendAsync(InvitationEmail.Build(renewal.Email!, renewal.TenantName!, options.Value.AcceptUrl, token), ct);
        }
        catch (EmailDeliveryException)
        {
            return EmailNotSent;
        }

        CancellationToken evenIfTheClientLeaves = CancellationToken.None;
        await transaction.CommitAsync(evenIfTheClientLeaves);
        return new SendOwnerInvitationResponse(renewal.InvitationId!.Value, renewal.Email!, renewal.ExpiresAt!.Value);
    }

    internal sealed record Renewal(string Result, Guid? InvitationId, string? Email, string? TenantName, DateTimeOffset? ExpiresAt);
}
