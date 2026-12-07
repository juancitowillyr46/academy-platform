Historia: [docs/backlog/epic-01-academies-members/hu-01-06-revoke-invitation.md](../../../docs/backlog/epic-01-academies-members/hu-01-06-revoke-invitation.md)

# Proposal: HU-01.06 Cancelar una invitación

## Why

El owner o admin necesita cancelar una invitación pendiente, para que el enlace deje de servir si se equivocó de correo o de rol. La base ya está lista: `revoked_at`, el índice único que excluye las canceladas, y aceptar o abrir una cancelada responde como si no existiera. Falta la ruta y la acción en el móvil.

## What Changes

- **API**: `POST /api/v1/tenants/{tenantId}/invitations/{invitationId}/revoke` (OWNER, ADMIN) → 200 `{ id, revokedAt }`.
  - Una aceptada o ya cancelada → 409 `INVITATION_NOT_PENDING`.
  - La invitación del dueño(a) → 403 `INSUFFICIENT_ROLE`: solo la cancela o renueva la plataforma (decisión del Product Owner, 2026-12-06).
  - La invitación nunca se borra; la cancelación queda en `audit_logs`.
- **Móvil**: la hoja de acciones de una invitación pendiente en «Miembros» (boceto 21b), con «Cancelar invitación» y su confirmación. La invitación del dueño(a) no tiene acciones.
- Sin tablas, políticas ni migración: la política de cambio de `tenant_invitations` ya exige OWNER o ADMIN y excluye las de rol OWNER.

## Capabilities

### New Capabilities
—

### Modified Capabilities
- `invitations`: agrega cancelar una invitación.
- `mobile-academy`: agrega la hoja de acciones de una invitación (la crea HU-01.11).

## Impact

- Módulo `Tenancy`: slice nuevo `RevokeInvitation`.
- Contrato: `apps/api/openapi/v1.json` y `packages/api-client` regenerados.
- `packages/domain`: el mensaje en español de `INVITATION_NOT_PENDING`.
- Móvil: la pantalla «Miembros» de `src/features/academy/`.
- Documentación: [6.2](../../../docs/conventions.md) (código `INVITATION_NOT_PENDING`).
- **Delicada (permisos):** el Product Owner revisa el PR.
