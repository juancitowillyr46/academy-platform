# EP-01 — Academias, miembros y acceso

**Estado:** Pendiente · **Prioridad:** MVP · **Esfuerzo:** 3 S + 3 M

**Descripción**
Que una academia exista con su owner y sume a su equipo de forma segura.
- **Incluye:** crear academia, ver mis academias, invitar, aceptar, deshabilitar o reactivar, datos legales.
- **No incluye:** revocar invitaciones (Post-MVP), marca blanca (EP-08), planes (EP-09).

**Criterios de aceptación**
- El operador crea Los Pumas desde Scalar con su owner.
- El owner invita a un entrenador; el entrenador acepta y solo ve Los Pumas.
- Un miembro deshabilitado recibe 404 al intentar entrar.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| POST | `/api/v1/platform/tenants` | HU-01.01 |
| GET | `/api/v1/me/tenants` | HU-01.02 |
| GET · POST | `/api/v1/tenants/{tenantId}/invitations` | HU-01.03 |
| POST | `/api/v1/invitations/{token}/accept` | HU-01.04 |
| GET | `/api/v1/tenants/{tenantId}/members` | HU-01.05 |
| PATCH | `/api/v1/tenants/{tenantId}/members/{memberId}` | HU-01.05 |
| GET · PUT | `/api/v1/tenants/{tenantId}/legal-profile` | HU-01.07 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| HU-01.01 | Crear academia con su owner | MVP | M | EP-00 | Pendiente |
| HU-01.02 | Ver mis academias | MVP | S | HU-01.01 | Pendiente |
| HU-01.03 | Invitar a un miembro | MVP | M | HU-01.01 | Pendiente |
| HU-01.04 | Aceptar una invitación | MVP | M | HU-01.03 | Pendiente |
| HU-01.05 | Deshabilitar o reactivar un miembro | MVP | S | HU-01.04 | Pendiente |
| HU-01.07 | Gestionar datos legales | MVP | S | HU-01.01 | Pendiente |
| HU-01.06 | Revocar una invitación | Post-MVP | S | HU-01.03 | Pendiente |

## HU-01.01 Crear academia con su owner
MVP · M · Depende de: EP-00 · Pendiente

**Descripción:** como administrador de plataforma, quiero crear una academia con su owner, para que pueda empezar a usar la plataforma.

**Criterios de aceptación**
1. `[Int]` Dado un administrador de plataforma, cuando crea una academia con nombre y slug válidos y el correo de un usuario existente, entonces se crean el tenant y la membresía OWNER en una sola operación → 201.
2. `[Int]` Dado un correo sin cuenta, cuando crea la academia, entonces se crea el tenant y una invitación con rol OWNER (solo la plataforma puede invitar como OWNER).
3. `[Int]` Dado un slug reservado, usado o con formato inválido, entonces responde 400 `VALIDATION_ERROR`.
4. `[Int]` Dado un usuario que no es administrador de plataforma, entonces responde 403 `INSUFFICIENT_ROLE`.

**Contrato**
- `POST /api/v1/platform/tenants` → 201 + `Location`
- Petición: `{ name, slug, businessType, ownerEmail }`
- Respuesta: `{ id, name, slug, businessType, status, ownerMemberId | ownerInvitationId }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE`

**Notas técnicas:** tablas `tenants`, `tenant_members`, `tenant_invitations`, `platform_admins`. Slug en minúsculas, números y guiones. Queda en `audit_logs`.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

## HU-01.02 Ver mis academias
MVP · S · Depende de: HU-01.01 · Pendiente

**Descripción:** como usuario, quiero ver las academias a las que pertenezco, para entrar a la que necesito.

**Criterios de aceptación**
1. `[Int]` Dado un usuario en dos academias, cuando consulta, entonces recibe ambas con su rol.
2. `[Int]` Dada una membresía DISABLED o un tenant SUSPENDED, entonces esa academia no aparece.
3. `[Int]` Dado un usuario sin membresías, entonces recibe una lista vacía (la app muestra "sin academia").

**Contrato**
- `GET /api/v1/me/tenants` → 200
- Respuesta: `[{ tenantId, name, slug, role, branding: { displayName, primaryColor, logoUrl } }]`
- Errores: 401 `UNAUTHENTICATED`

**Notas técnicas:** no lleva `tenantId` en la ruta; es la única consulta que cruza tenants y solo devuelve las membresías del propio usuario.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

## HU-01.03 Invitar a un miembro
MVP · M · Depende de: HU-01.01 · Pendiente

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
**Impacto en arquitectura:** primer uso del puerto `IEmailSender`.
**Impacto en documentación:** catálogo de errores ([6.2](../conventions.md#62-api-rest)): `ALREADY_MEMBER`.

## HU-01.04 Aceptar una invitación
MVP · M · Depende de: HU-01.03 · Pendiente

**Descripción:** como invitado, quiero aceptar la invitación, para tener acceso a la academia.

**Criterios de aceptación**
1. `[Int]` Dado un usuario con sesión, token válido y correo coincidente, cuando acepta, entonces se crea la membresía y se marca `accepted_at` → 200.
2. `[Int]` Dado un token vencido, revocado o ya usado, entonces responde 410 `INVITATION_EXPIRED`.
3. `[Int]` Dado un correo distinto al de la invitación, entonces responde 403 `INVITATION_EMAIL_MISMATCH`.
4. `[Int]` Dado un usuario que ya pertenece a otra academia, cuando acepta, entonces conserva sus otras membresías.

**Contrato**
- `POST /api/v1/invitations/{token}/accept` → 200
- Respuesta: `{ tenantId, name, role }`
- Errores: 401 `UNAUTHENTICATED` · 403 `INVITATION_EMAIL_MISMATCH` · 410 `INVITATION_EXPIRED`

**Notas técnicas:** no lleva `tenantId` en la ruta; el tenant sale de la invitación.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../conventions.md#62-api-rest)): `INVITATION_EXPIRED`, `INVITATION_EMAIL_MISMATCH`.

## HU-01.05 Deshabilitar o reactivar un miembro
MVP · S · Depende de: HU-01.04 · Pendiente

**Descripción:** como owner, quiero quitarle o devolverle el acceso a un miembro, para controlar quién ve la academia.

**Criterios de aceptación**
1. `[Int]` Dado un owner, cuando cambia un miembro a DISABLED, entonces ese miembro recibe 404 al entrar a la academia; su cuenta de Auth no se toca.
2. `[Int]` Dado un owner que intenta deshabilitarse a sí mismo (único OWNER), entonces responde 409 `LAST_OWNER`.
3. `[Int]` Dado el cambio, entonces queda en `audit_logs`.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/members` → 200, lista paginada `{ id, fullName, email, role, status, joinedAt }`
- `PATCH /api/v1/tenants/{tenantId}/members/{memberId}` → 200
- Petición: `{ status }` (`ACTIVE`, `DISABLED`)
- Errores: 403 `INSUFFICIENT_ROLE` · 404 · 409 `LAST_OWNER`

**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../conventions.md#62-api-rest)): `LAST_OWNER`.

## HU-01.07 Gestionar datos legales de la academia
MVP · S · Depende de: HU-01.01 · Pendiente

**Descripción:** como owner, quiero registrar los datos legales de mi academia, para poder emitir facturas y cumplir la protección de datos.

**Criterios de aceptación**
1. `[Int]` Dado un owner, cuando guarda razón social, tipo y número de identificación, régimen, dirección, municipio (DANE) y correo, entonces quedan guardados → 200.
2. `[Int]` Dado un dato obligatorio faltante, entonces responde 400 `VALIDATION_ERROR` con el campo.
3. `[Int]` Dada la aceptación del contrato de transmisión, entonces se guardan su versión y fecha.

**Contrato**
- `GET · PUT /api/v1/tenants/{tenantId}/legal-profile` → 200
- Petición: `{ legalName, taxIdType, taxId, taxIdDv, taxRegime, address, cityCode, phone, email, dpaAcceptedVersion }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE`

**Notas técnicas:** tabla `tenant_legal_profiles` (1 a 1). Las credenciales de facturación no van aquí (HU-06.01).
**Impacto en arquitectura:** —
**Impacto en documentación:** —

## HU-01.06 Revocar una invitación
Post-MVP · S · Depende de: HU-01.03 · Pendiente — *por refinar*

**Descripción:** como owner o admin, quiero cancelar una invitación pendiente, para que el enlace deje de servir.
