# HU-01.03 Invitar a un miembro
MVP · M · Depende de: HU-01.01

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner o admin, quiero invitar a una persona por correo con un rol, para que se una a mi academia.

**Criterios de aceptación**
1. `[Int]` Dado un owner, cuando invita con un correo y el rol STAFF, entonces se crea la invitación con vencimiento y se envía el correo → 201.
2. `[Int]` Dado un STAFF o VIEWER, cuando intenta invitar, entonces responde 403 `INSUFFICIENT_ROLE`.
3. `[Unit]` Dado el rol OWNER en la petición, entonces responde 400 `VALIDATION_ERROR`.
4. `[Int]` Dado un correo que ya es miembro activo, entonces responde 409 `ALREADY_MEMBER`.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/invitations` → 201
- Petición: `{ email, role }` (`ADMIN`, `STAFF`, `VIEWER`)
- Respuesta: `{ id, email, role, expiresAt }`
- `GET /api/v1/tenants/{tenantId}/invitations?status=PENDING` → 200, lista paginada
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 409 `ALREADY_MEMBER`

**Notas técnicas:** se guarda solo el hash (SHA-256) del token; el correo sale por `IEmailSender` (Mailpit en local).
**Nota de HU-01.01:** las invitaciones OWNER se crean con la academia, sin enviar el correo. Esta historia debe permitir a la plataforma enviarlas con un token nuevo (el hash anterior deja de valer). Se define al evaluarla.
**Impacto en arquitectura:** primer uso del puerto `IEmailSender`.
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `ALREADY_MEMBER`.
