## Context

Comprobado en Supabase local con una función temporal: `app_api` no ve invitaciones sin academia en la sesión ni puede crear la membresía; la función acepta y rechaza bien cada caso (otro correo, desconocida, usada, miembro activo, deshabilitado, correo sin confirmar). Sin comprobar: el flujo por la API, la academia suspendida, el historial y las aceptaciones simultáneas (criterios 1, 7, 8 y 9).

## Goals / Non-Goals

**Goals:** que el dueño del correo invitado entre a la academia, una sola vez.

**Non-Goals:** pantalla del enlace, crear `profiles`, rechazar invitaciones, reactivar miembros.

## Contrato

`POST /api/v1/invitations/{token}/accept` (Bearer, sin cuerpo)
- 200: `{ tenantId, name, role }`.
- 401 `UNAUTHENTICATED` · 403 `EMAIL_NOT_CONFIRMED` · 403 `INVITATION_EMAIL_MISMATCH` · 403 `TENANT_SUSPENDED` · 409 `ALREADY_MEMBER` · 409 `MEMBER_DISABLED` · 410 `INVITATION_EXPIRED`.

## Decisions

- **Función `accept_invitation(p_token_hash, p_member_id, p_request_id)`:** `security definer`, `search_path = ''`, solo la ejecuta `app_api`. El usuario sale de `auth.uid()` y el correo de `auth.users`, nunca de un parámetro ni del JWT. La academia y el rol salen de la invitación. Alternativa descartada: políticas para el invitado (darían más acceso).
- **Orden:** invitación válida → correo confirmado → correo igual → academia activa → no es miembro. Así quien no es el dueño del correo no conoce el estado de la academia. Si algo falla, no escribe nada.
- **Concurrencia:** bloquea la invitación (`for update`). El segundo espera y después la ve usada: 410. Si la invitación se renueva a la vez, el token anterior deja de existir: 410.
- **Membresía existente:** no se toca. Una invitación no devuelve un acceso que se quitó.
- **Auditoría:** dos filas con el formato del interceptor: CREATE de `tenant_members` y UPDATE de `tenant_invitations` (solo `accepted_at`, sin token ni hash).
- **Token en la URL:** es de un solo uso, vence en 7 días y exige el correo correcto. La API no registra rutas; el proxy queda en pendientes.
- **Hash:** `InvitationToken.HashOf(value)`, usado por `Create` y por este slice. No se valida la forma del token: uno mal formado es desconocido (410).

## Archivos

- `Modules/Tenancy/Features/AcceptInvitation/*`, `Domain/InvitationToken.cs`, `TenancyModule.cs`.
- `database/functions/accept_invitation.sql`, `database/roles/app_api.sql`, `RawSqlRules.cs`.

## Migration Plan

Una migración `AddAcceptInvitation` con la función; `Down` la quita. Después se ejecuta `roles/app_api.sql`.

## Risks / Trade-offs

- [La nube no exige confirmar el correo] → la regla 403 no protegería; queda en pendientes, antes de HU-00.08.
- [Doble clic] → la segunda respuesta es 410 aunque la primera funcionó; la app vuelve a pedir su lista de academias.
- [El invitado no tiene `profiles`] → se resuelve al evaluar HU-01.05.
- [Otra función escribe historial fuera del interceptor] → excepción documentada y probada.
