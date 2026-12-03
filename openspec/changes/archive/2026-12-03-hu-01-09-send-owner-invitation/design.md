## Context

Comprobado en Supabase local con una función temporal: el administrador no ve la invitación; la función la renueva y deja historial; un usuario que no es administrador es rechazado; `anon` y `authenticated` no la ejecutan. Sin comprobar: el envío completo y los envíos simultáneos (criterio 7).

## Goals / Non-Goals

**Goals:** enviar o reenviar la invitación OWNER sin dar acceso a la academia.

**Non-Goals:** envío automático, corregir el correo, aceptar la invitación.

## Contrato

`POST /api/v1/platform/tenants/{id}/owner-invitation/send` (Bearer, sin cuerpo)
- 200: `{ id, email, expiresAt }`.
- 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `NO_PENDING_INVITATION` · 503 `EMAIL_NOT_SENT`.

## Decisions

- **Permiso:** la política `PlatformAdmin`, y la función lo repite con `auth.uid()` en `platform_admins`, antes de mirar la academia.
- **Función `renew_owner_invitation(p_tenant_id, p_token_hash, p_request_id)`:** `security definer`, `search_path = ''`, solo la ejecuta `app_api`. Bloquea la fila (`for update`) y solo toca la invitación OWNER sin aceptar ni revocar. Devuelve `NOT_PLATFORM_ADMIN`, `TENANT_NOT_FOUND`, `TENANT_SUSPENDED`, `NO_PENDING_INVITATION` o `RENEWED` con id, correo, nombre de la academia y vencimiento; los cuatro primeros sin escribir nada. Alternativa descartada: políticas para el administrador (darían más acceso).
- **Auditoría:** la función escribe una fila UPDATE con el formato del interceptor: solo `token_hash` (como `[REDACTED]`) y `expires_at`.
- **Transacción:** igual que HU-01.03: se renueva, se envía y después se confirma. La fila queda bloqueada hasta 10 segundos; un segundo envío espera y después renueva otra vez.
- **Sin duplicar:** `InvitationToken` (valor y hash) e `InvitationEmail` (texto) pasan a `Domain/`; `InviteMember` los usa sin cambiar su comportamiento.
- **Ruta con `{id}`:** es una ruta de plataforma, fuera del grupo de academia (B3); no fija `ITenantContext`.

## Archivos

- `Modules/Tenancy/Features/SendOwnerInvitation/*`, `Domain/InvitationToken.cs`, `Domain/InvitationEmail.cs`, `InviteMemberHandler.cs`, `TenancyModule.cs`.
- `database/functions/renew_owner_invitation.sql`, `database/roles/app_api.sql`, `RawSqlRules.cs`.

## Migration Plan

Una migración `AddRenewOwnerInvitation` con la función; `Down` la quita. Después se ejecuta `roles/app_api.sql`.

## Risks / Trade-offs

- [Correo del owner mal escrito] → el enlace llega a otra persona; aceptar exige una cuenta con ese correo (HU-01.04). Queda en pendientes.
- [El administrador olvida enviar] → aceptado; puede enviarla cuando quiera.
- [Sale el correo y falla la confirmación] → se envía otra vez.
- [Otra función escribe historial fuera del interceptor] → excepción documentada y probada.
