using System.Buffers.Text;
using System.Data.Common;
using System.Security.Cryptography;
using System.Text;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Options;

namespace AcademyPlatform.Modules.Tenancy.Features.InviteMember;

public sealed class InviteMemberHandler(
    AppDbContext db, ITenantContext tenant, ICurrentUser currentUser, IEmailSender emails, IOptions<InvitationOptions> options)
{
    private const string UniqueViolation = "23505";
    private const int ValidDays = 7;

    private static readonly Error AlreadyMember = new("ALREADY_MEMBER", "Ya es miembro", "Esa persona ya es miembro de la academia.", StatusCodes.Status409Conflict);
    private static readonly Error MemberDisabled = new("MEMBER_DISABLED", "Miembro deshabilitado", "Esa persona es un miembro deshabilitado. Reactívala para devolverle el acceso.", StatusCodes.Status409Conflict);
    private static readonly Error EmailNotSent = new("EMAIL_NOT_SENT", "Correo no enviado", "No se pudo enviar el correo. Intenta de nuevo más tarde.", StatusCodes.Status503ServiceUnavailable);

    public async Task<Result<InviteMemberResponse>> Handle(InviteMemberRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        string email = request.Email.ToLowerInvariant();
        InvitationRole role = request.Role!.Value; // the validator requires it

        // app_api cannot read auth.users: the function answers only about the academy of the session.
        string? status = (await db.Database
            .SqlQuery<string?>($"""select public.member_status_by_email({email}) as "Value" """)
            .ToListAsync(ct))[0];
        switch (status)
        {
            case "ACTIVE":
                return AlreadyMember;
            case "DISABLED":
                return MemberDisabled;
        }

        string tenantName = await db.Set<Tenant>().Where(t => t.Id == tenant.TenantId).Select(t => t.Name).SingleAsync(ct);
        try
        {
            return await SaveAndSendAsync(email, role, tenantName, ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is DbException { SqlState: UniqueViolation })
        {
            // Another request just invited the same email: renew that invitation.
            db.ChangeTracker.Clear();
            return await SaveAndSendAsync(email, role, tenantName, ct);
        }
    }

    // The email goes out before the commit: if it fails, nothing is saved and the previous link still works.
    private async Task<Result<InviteMemberResponse>> SaveAndSendAsync(string email, InvitationRole role, string tenantName, CancellationToken ct)
    {
        string token = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
        await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(ct);

        TenantInvitation? invitation = await db.Set<TenantInvitation>()
            .SingleOrDefaultAsync(i => i.Email == email && i.AcceptedAt == null && i.RevokedAt == null && i.Role != InvitationRole.Owner, ct);
        if (invitation is null)
        {
            invitation = new TenantInvitation { Id = Guid.CreateVersion7(), Email = email };
            db.Add(invitation);
        }

        invitation.Role = role;
        invitation.TokenHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        invitation.InvitedBy = currentUser.UserId;
        invitation.ExpiresAt = DateTimeOffset.UtcNow.AddDays(ValidDays);
        await db.SaveChangesAsync(ct);

        try
        {
            await emails.SendAsync(BuildEmail(email, tenantName, token), ct);
        }
        catch (EmailDeliveryException)
        {
            return EmailNotSent;
        }

        await transaction.CommitAsync(CancellationToken.None); // the email is already out, even if the client leaves
        return new InviteMemberResponse(invitation.Id, invitation.Email, invitation.Role, invitation.ExpiresAt);
    }

    private EmailMessage BuildEmail(string to, string tenantName, string token)
    {
        string name = string.Concat(tenantName.Select(c => char.IsControl(c) ? ' ' : c)); // it goes in a header
        string link = $"{options.Value.AcceptUrl.TrimEnd('/')}/{token}";
        return new EmailMessage(to, $"Invitación a {name}", $"""
            Hola:

            Te invitaron a unirte a {name}. Abre este enlace para aceptar:

            {link}

            El enlace vence en {ValidDays} días. Si no esperabas este correo, ignóralo.
            """);
    }
}
