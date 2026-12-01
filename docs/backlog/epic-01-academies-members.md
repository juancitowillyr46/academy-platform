# EP-01 — Academias, miembros y acceso

**Estado:** Pendiente · **Prioridad:** MVP · **Esfuerzo:** 3 S + 3 M

**Descripción**
Que una academia exista con su owner y sume a su equipo de forma segura.
- **Incluye:** crear academia, ver mis academias, invitar, aceptar, deshabilitar o reactivar, datos legales.
- **No incluye:** revocar invitaciones (Post-MVP), autorregistro de academias (HU-01.08, Post-MVP), marca blanca (EP-08), planes (EP-09).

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
| POST | `/api/v1/tenants` (autorregistro) | HU-01.08 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| HU-01.01 | Crear academia con su owner | MVP | M | EP-00 | Pendiente |
| HU-01.02 | Ver mis academias | MVP | S | HU-01.01 | Pendiente |
| HU-01.03 | Invitar a un miembro | MVP | M | HU-01.01 | Pendiente |
| HU-01.04 | Aceptar una invitación | MVP | M | HU-01.03 | Pendiente |
| HU-01.05 | Deshabilitar o reactivar un miembro | MVP | S | HU-01.04 | Pendiente |
| HU-01.07 | Gestionar datos legales | MVP | S | HU-01.01 | Pendiente |
| HU-01.06 | Revocar una invitación | Post-MVP | S | HU-01.03 | Pendiente |
| HU-01.08 | Registrar mi academia (autorregistro) | Post-MVP | M | EP-09, HU-03.05 | Pendiente |

## HU-01.01 Crear academia con su owner
MVP · M · Depende de: EP-00 · Pendiente

**Descripción:** como administrador de plataforma, quiero crear una academia con su owner, para que pueda empezar a usar la plataforma.

**Criterios de aceptación**
1. `[Int]` Dado un administrador de plataforma, cuando crea una academia con nombre y slug válidos y el correo de un usuario existente, entonces se crean el tenant y la membresía OWNER en una sola operación → 201.
2. `[Int]` Dado un correo sin cuenta, cuando crea la academia, entonces se crea el tenant y una invitación con rol OWNER (solo la plataforma puede invitar como OWNER).
3. `[Int]` Dado un slug enviado que está reservado, usado o con formato inválido, entonces responde 400 `VALIDATION_ERROR`.
4. `[Int]` Dado un usuario que no es administrador de plataforma, entonces responde 403 `INSUFFICIENT_ROLE`.
5. `[Unit]` Dada una petición sin slug, cuando el nombre es "Academia Los Pumas F.C.", entonces se genera `academia-los-pumas-fc`; si ese slug está en uso o reservado, `academia-los-pumas-fc-2`.

**Contrato**
- `POST /api/v1/platform/tenants` → 201 + `Location`
- Petición: `{ name, slug?, businessType, ownerEmail }` (`slug` opcional: si no viene, se genera)
- Respuesta: `{ id, name, slug, businessType, status, ownerMemberId | ownerInvitationId }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE`

**Notas técnicas:** tablas `tenants`, `tenant_members`, `tenant_invitations`, `platform_admins`. Slug en minúsculas, números y guiones. Queda en `audit_logs`. La función `create_tenant` no se ata al administrador de plataforma: la reutiliza el autorregistro (HU-01.08).

**Generador de slug** (lo reutiliza HU-01.08): quita tildes y eñes y pasa a minúsculas; cambia todo lo que no sea letra o número por un guion, une guiones repetidos y recorta los de los extremos; máximo 40 caracteres, cortando en un guion; si el resultado está reservado o en uso, agrega `-2`, `-3`, … La lista de reservados (`www`, `api`, `app`, `admin`, `mail`, …) vive en la configuración de la API. Si dos altas chocan en el índice único, se reintenta con el siguiente sufijo.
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

**Notas técnicas:** tabla `tenant_legal_profiles` (1 a 1). Las credenciales de facturación no van aquí (HU-06.01). En el MVP la aceptación del contrato de transmisión es el contrato firmado: el operador registra su versión y fecha (`dpa_accepted_version`, `dpa_accepted_at`). Con el autorregistro (HU-01.08) pasa a `agreement_acceptances`.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

## HU-01.06 Revocar una invitación
Post-MVP · S · Depende de: HU-01.03 · Pendiente — *por refinar*

**Descripción:** como owner o admin, quiero cancelar una invitación pendiente, para que el enlace deje de servir.

## HU-01.08 Registrar mi academia
Post-MVP · M · Depende de: EP-09, HU-03.05 · Pendiente — *por refinar*

**Descripción:** como administrador de un club, quiero registrar mi academia desde el móvil con mis datos como owner, para empezar a usar la plataforma sin depender del operador.

**Flujo (Supabase Auth + API, en dos pasos)**
1. **Cuenta:** el móvil llama a Supabase Auth (`signUp` con correo, contraseña y `full_name`) y Supabase envía el correo de confirmación. La API no maneja contraseñas ni usa la `service_role`.
2. **Sesión:** con el correo confirmado, el usuario inicia sesión; `GET /me/tenants` (HU-01.02) devuelve la lista vacía y la app ofrece "Registrar mi academia".
3. **Academia:** el móvil llama a `POST /api/v1/tenants`. En una transacción, la API crea el tenant y la membresía OWNER con `create_tenant` (la misma de HU-01.01), actualiza `profiles`, crea la suscripción `TRIALING` y registra las aceptaciones.
4. **Primer lugar (opcional):** el móvil llama a `POST /api/v1/tenants/{tenantId}/venues` (HU-03.05). Si se omite o falla, la academia ya existe y el lugar se agrega después.

**Criterios de aceptación (iniciales)**
1. `[Int]` Dado un usuario con correo confirmado que no ha creado academias por autorregistro, cuando registra su academia, entonces se crean el tenant (con el slug generado a partir del nombre, como en HU-01.01), la membresía OWNER, la suscripción `TRIALING` (con `trial_ends_at` según `trial_days` del plan de autorregistro) y las aceptaciones de términos y contrato de transmisión → 201.
2. `[Int]` Dada una petición sin la versión vigente de los términos o del contrato de transmisión, entonces responde 400 `VALIDATION_ERROR`.
3. `[Int]` Dado un usuario que ya creó una academia por autorregistro, entonces responde 409 `TENANT_LIMIT_REACHED` (más academias las crea el operador con HU-01.01).
4. `[Int]` Dado el registro, entonces el owner es siempre el usuario del token; la petición no puede indicar otro.
5. `[M]` En el móvil, el asistente sigue cuenta → confirmar correo → academia → "¿Dónde entrenan?"; el último paso se puede omitir y, si se completa, crea el lugar con HU-03.05.

**Contrato (borrador)**
- `POST /api/v1/tenants` → 201 + `Location` (requiere sesión; sin `tenantId` en la ruta, como `/me/tenants`)
- Petición: `{ name, businessType, ownerFullName, ownerPhone, termsAcceptedVersion, dpaAcceptedVersion }`
- Respuesta: `{ tenantId, name, slug, role, trialEndsAt }`
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 409 `TENANT_LIMIT_REACHED`

**Notas técnicas:**
- La "sede principal" es el primer lugar de entrenamiento (`venues`, ADR 0021); no se crean sucursales. El lugar no va en este endpoint para no acoplar el módulo Tenancy con Groups: lo crea el endpoint de HU-03.05.
- Módulos: el slice vive en Tenancy (`Features/RegisterTenant`). La suscripción de prueba y las aceptaciones son del módulo Platform: Tenancy las pide por `Platform.Contracts`, dentro de la misma transacción.
- Slug: lo genera la API con el generador de HU-01.01; el usuario no lo ve ni lo elige. Cambiarlo cuando el subdominio sea visible queda para EP-08.
- Aceptaciones: tabla nueva `agreement_acceptances` (zona Plataforma). Esta HU la crea y migra `dpa_accepted_version` y `dpa_accepted_at` desde `tenant_legal_profiles`.
- Prueba gratis: plan marcado con `is_signup_default` y duración `trial_days` (EP-09). El vencimiento lo maneja HU-09.06.
- Contra el abuso: correo confirmado y una academia por autorregistro por usuario. CAPTCHA, en pendientes.
- En producción, Supabase Auth necesita un SMTP propio para los correos de confirmación.

**Impacto en arquitectura:** tabla nueva `agreement_acceptances`; `create_tenant` compartida con HU-01.01.
**Impacto en documentación:** [5.4](../data-model.md#54-diccionario-de-datos) (`agreement_acceptances`; quitar `dpa_*` de `tenant_legal_profiles`), [5.6](../data-model.md#56-valores-de-listas-cerradas), [4.4](../security.md#44-protección-de-datos-colombia) (dónde queda la aceptación del contrato de transmisión), catálogo de errores ([6.2](../conventions.md#62-api-rest)): `TENANT_LIMIT_REACHED`.
