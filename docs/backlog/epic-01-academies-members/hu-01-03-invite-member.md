# HU-01.03 Invitar a un miembro
MVP · M · Depende de: HU-01.01

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-01-03-invite-member

**Descripción:** como owner o admin, quiero invitar a una persona por correo con un rol, para que se una a mi academia.

**Criterios de aceptación**
1. `[Int]` Dado un owner, cuando invita con un correo y el rol STAFF, entonces se crea la invitación, que vence en 7 días, y se envía el correo con el enlace → 201. La base guarda solo el hash del token y el historial no muestra ni el token ni el hash.
2. `[Int]` Dado un STAFF o VIEWER, cuando intenta invitar o ver las invitaciones, entonces responde 403 `INSUFFICIENT_ROLE`.
3. `[Unit]` Dado el rol OWNER en la petición, entonces responde 400 `VALIDATION_ERROR`.
4. `[Int]` Dado un correo que ya es miembro activo, entonces responde 409 `ALREADY_MEMBER`; si el miembro está deshabilitado, 409 `MEMBER_DISABLED`. No se crea la invitación ni se envía el correo.
5. `[Int]` Dado un correo con una invitación sin aceptar, cuando se invita otra vez, entonces se renueva la misma invitación (token, vencimiento y rol) y el enlace anterior deja de valer → 201. Dos invitaciones simultáneas al mismo correo dejan una sola. Una invitación OWNER no cambia.
6. `[Int]` Dado un fallo al enviar el correo, entonces responde 503 `EMAIL_NOT_SENT` y no se guarda ningún cambio.
7. `[Int]` Dado un owner o admin, cuando pide las invitaciones pendientes, entonces recibe la lista paginada, sin las aceptadas, revocadas ni vencidas.
8. `[Int]` Dado un miembro de la academia A, cuando invita o ve invitaciones de la academia B, entonces responde 404, y sus listas y la comprobación de miembros solo usan datos de A.
9. `[E2E]` Dado Supabase local, cuando se envía un correo con el adaptador, entonces llega a Mailpit.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/invitations` → 201 + `Location`
- Petición: `{ email, role }` (`ADMIN`, `STAFF`, `VIEWER`)
- Respuesta: `{ id, email, role, expiresAt }`
- `GET /api/v1/tenants/{tenantId}/invitations?status=PENDING` → 200, lista paginada `{ id, email, role, expiresAt }`. `PENDING` es el único valor y el valor por defecto.
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `ALREADY_MEMBER` · 409 `MEMBER_DISABLED` · 503 `EMAIL_NOT_SENT`

**Notas técnicas:** se guarda solo el hash (SHA-256) del token; el correo sale por `IEmailSender` (SMTP: Mailpit en local; Resend es el candidato para producción). La dirección del enlace y los datos del correo van en la configuración. Un ADMIN puede invitar a otro ADMIN. Sin límite de envíos en el piloto ([pendientes](../../open-questions.md)).
**Nota de HU-01.01:** la invitación OWNER la envía la plataforma en [HU-01.09](hu-01-09-send-owner-invitation.md).
**Impacto en arquitectura:** primer uso del puerto `IEmailSender`, proyecto `Providers.Email`; control por rol `RequireTenantRole`; función `member_status_by_email` e índice único de invitaciones pendientes.
**Impacto en documentación:** [3.2 a 3.4 y 3.7](../../architecture.md) (proyecto, puerto y Mailpit), [4.3](../../security.md) (renovación, miembro deshabilitado, HU-01.09 envía la invitación OWNER), [5.4](../../data-model.md) (índice), catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `ALREADY_MEMBER`, `MEMBER_DISABLED`, `EMAIL_NOT_SENT`; `apps/api/CLAUDE.md` (proyecto nuevo).
