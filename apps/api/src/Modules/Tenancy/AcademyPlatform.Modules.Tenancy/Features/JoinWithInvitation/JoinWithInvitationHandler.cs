using AcademyPlatform.Modules.Tenancy.Features.PreviewInvitation;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;

namespace AcademyPlatform.Modules.Tenancy.Features.JoinWithInvitation;

/// <summary>
/// Creates the account of an invited user, already confirmed and with the invitation's email (ADR 0033).
/// Does not accept: the app then signs in and accepts (HU-01.04), so the database acts only for the session user.
/// </summary>
public sealed class JoinWithInvitationHandler(PreviewInvitationHandler preview, IUserAccounts accounts)
{
    private static readonly Error AccountExists = new("ACCOUNT_EXISTS", "Ya tienes cuenta", "Ese correo ya tiene una cuenta. Entra con tu contraseña para aceptar la invitación.", StatusCodes.Status409Conflict);

    public async Task<Result<JoinWithInvitationResponse>> Handle(string token, JoinWithInvitationRequest request, CancellationToken ct)
    {
        Result<PreviewInvitationResponse> invitation = await preview.Handle(token, ct);
        if (!invitation.IsSuccess)
        {
            return invitation.Error;
        }

        string email = invitation.Value.Email;
        bool created = await accounts.TryCreateConfirmedAsync(new NewUserAccount(email, request.Password, request.FullName.Trim(), request.Phone), ct);
        return created ? new JoinWithInvitationResponse(email) : AccountExists;
    }
}
