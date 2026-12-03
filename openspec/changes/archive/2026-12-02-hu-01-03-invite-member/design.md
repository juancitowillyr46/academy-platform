## Context

Comprobado en Supabase local: RLS ya limita las invitaciones a OWNER y ADMIN de la academia y bloquea el rol OWNER; permite dos invitaciones al mismo correo; `app_api` no lee `auth.users`; el puerto SMTP de Mailpit está cerrado y se abre con `[local_smtp]` y `smtp_port`. Sin comprobar: el envío desde .NET y en CI.

## Goals / Non-Goals

**Goals:** invitar y ver pendientes, sin exponer el token y sin atarse a un proveedor de correo.

**Non-Goals:** aceptar, revocar, enviar la invitación OWNER, límite de envíos, cola de correos y conectar Resend.

## Contrato

`POST /api/v1/tenants/{tenantId}/invitations` (Bearer)
- Petición: `{ email, role }`. `email` hasta 254 caracteres, se guarda en minúsculas; `role`: `ADMIN`, `STAFF`, `VIEWER`.
- 201 + `Location: /api/v1/tenants/{tenantId}/invitations/{id}`, también al renovar: `{ id, email, role, expiresAt }`. Todavía no hay `GET` para esa ruta.
- 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `ALREADY_MEMBER` · 409 `MEMBER_DISABLED` · 503 `EMAIL_NOT_SENT`.

`GET /api/v1/tenants/{tenantId}/invitations?status=PENDING&page&pageSize` (Bearer)
- 200: `{ items: [{ id, email, role, expiresAt }], page, pageSize, totalCount, totalPages }`, las más recientes primero. Sin `status` usa `PENDING`; otro valor responde 400.
- 400 · 401 · 403 · 404, con los mismos códigos.

## Decisions

- **Permiso:** `RequireTenantRole` es un filtro de endpoint que lee `ITenantContext.Role`, después de B3 y antes de validar (6.1 ya lo nombra). RLS lo repite. Un JSON ilegible responde 400 antes de los filtros, igual para cualquier academia: no revela nada.
- **Miembro existente:** función `member_status_by_email(p_email)`, `security definer` y `search_path = ''`. La academia sale de `app.tenant_id`, no de un parámetro, y exige `has_role` OWNER o ADMIN. Devuelve `ACTIVE`, `DISABLED` o nada. Solo `app_api` la ejecuta.
- **Token:** 32 bytes aleatorios en base64url, solo en el correo. Se guarda el SHA-256 en hexadecimal del texto del token (HU-01.04 debe calcularlo igual). Nunca se registra en logs.
- **Renovar:** se actualiza la fila pendiente, aunque esté vencida. Un índice único parcial en `(tenant_id, email)`, con `accepted_at is null and revoked_at is null and role <> 'OWNER'`, impide duplicados. Si dos altas chocan, la segunda reintenta una vez como renovación. Si hay una invitación OWNER pendiente para ese correo, no se toca y se crea otra aparte.
- **Correo y transacción:** se guarda, se envía y después se confirma la transacción. Si el envío falla, se deshace todo: al renovar, el enlace anterior sigue valiendo. El envío tiene un límite de 10 segundos. Alternativa descartada: una cola (outbox), que hoy no existe y la historia no pide.
- **Puerto:** `IEmailSender` en `Shared.Contracts` recibe destinatario, asunto y texto, y lanza `EmailDeliveryException` si falla. El adaptador SMTP vive en `Providers.Email` (MailKit), que solo el host referencia. Cambiar de proveedor no toca Tenancy: Resend puede entrar por SMTP con configuración o con otro adaptador. Se supone que Resend admite SMTP; se confirma al elegirlo.
- **Contenido:** texto sin HTML, con el nombre de la academia sin saltos de línea; evita inyectar código o cabeceras.
- **Configuración:** `Email` (`Host`, `Port`, `Security`, `User`, `Password`, `From`) e `Invitations:AcceptUrl`, validadas al arrancar. `Security` es `StartTls` por defecto; local usa `None`. La contraseña va en User Secrets o variables de entorno.

## Archivos

- `Modules/Tenancy/Features/InviteMember/*`, `Features/ListInvitations/*`, `TenantInvitation.cs` (índice), `TenancyModule.cs`.
- `Shared.Contracts/IEmailSender.cs`, `EmailDeliveryException.cs`; `Shared.Infrastructure/Tenancy/RequireTenantRole`.
- `Providers/AcademyPlatform.Providers.Email/*`; registro en `Program.cs`, `.slnx`, `Directory.Packages.props`, `DependencyRules.cs`, `SolutionStructureTests.cs`.
- `database/functions/member_status_by_email.sql`, `database/roles/app_api.sql`, `RawSqlRules.cs` (solo el handler de invitar), `supabase/config.toml`, `appsettings.json`.

## Migration Plan

Una migración `AddInvitationRules`: índice y función. Falla si ya hay invitaciones pendientes duplicadas, sin borrar datos (en local hay cero). `Down` quita ambos. Después se ejecuta `roles/app_api.sql`.

## Risks / Trade-offs

- [Sale el correo y falla la confirmación] → el enlace no sirve; se invita otra vez.
- [Correo lento] → la transacción espera hasta 10 segundos.
- [Envío masivo por un owner o admin] → aceptado en el piloto; queda en pendientes.
- [La función revela correos] → solo responde a OWNER y ADMIN sobre su academia, y hay prueba de aislamiento.
