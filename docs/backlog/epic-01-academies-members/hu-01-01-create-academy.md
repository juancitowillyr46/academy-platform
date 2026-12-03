# HU-01.01 Crear academia con su owner
MVP · M · Depende de: HU-00.01 a HU-00.07, HU-00.10

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-01-01-create-academy

**Descripción:** como administrador de plataforma, quiero crear una academia con su owner, para que pueda empezar a usar la plataforma.

**Criterios de aceptación**
1. `[Int]` Dado un administrador de plataforma, cuando crea una academia con nombre y slug válidos y el correo confirmado de un usuario existente, entonces se crean el tenant y la membresía OWNER en una sola operación → 201.
2. `[Int]` Dado un correo sin cuenta o con una cuenta sin confirmar, cuando crea la academia, entonces se crea el tenant y una invitación con rol OWNER que vence en 7 días (solo la plataforma puede invitar como OWNER; la base rechaza que un miembro cree o cambie una invitación OWNER).
3. `[Int]` Dado un slug enviado que está reservado o con formato inválido, entonces responde 400 `VALIDATION_ERROR`; si ya está en uso, 409 `SLUG_TAKEN`.
4. `[Int]` Dado un usuario que no es administrador de plataforma, entonces responde 403 `INSUFFICIENT_ROLE`.
5. `[Unit]` Dada una petición sin slug, cuando el nombre es "Academia Los Pumas F.C.", entonces se genera `academia-los-pumas-fc`; si ese slug está en uso o reservado, `academia-los-pumas-fc-2`.
6. `[Int]` Dada una academia creada, entonces `audit_logs` guarda el alta de la academia y de la membresía o la invitación, en la misma transacción, con el administrador como autor y sin el valor de `token_hash`; si la operación falla, no queda ninguna fila.
7. `[Int]` Dado un administrador de plataforma, cuando crea una academia, entonces no puede leer ni escribir datos de ninguna academia de la que no es miembro; y un usuario que no es administrador, `anon` y `authenticated` no pueden crear academias directamente en la base.
8. `[Int]` Dadas dos altas simultáneas con el mismo nombre y sin slug, entonces se crean las dos con slugs distintos.

**Contrato**
- `POST /api/v1/platform/tenants` → 201 + `Location`
- Petición: `{ name, slug?, businessType, ownerEmail }` (`slug` opcional: si no viene, se genera)
- Respuesta: `{ id, name, slug, businessType, status, ownerMemberId | ownerInvitationId }`
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 409 `SLUG_TAKEN`

**Notas técnicas:** tablas `tenants`, `tenant_members`, `tenant_invitations`, `platform_admins`. Slug en minúsculas, números y guiones. Queda en `audit_logs` (criterio 6): como el administrador no es miembro, lo escribe la función de la base, única excepción al interceptor. La invitación no se envía aquí: HU-01.03 la envía con un token nuevo. La función `create_tenant` no se ata al administrador de plataforma: la reutiliza el autorregistro (HU-01.08).

**Generador de slug** (lo reutiliza HU-01.08): quita tildes, eñes y puntos, y pasa a minúsculas; cambia todo lo que no sea letra o número por un guion, une guiones repetidos y recorta los de los extremos; máximo 40 caracteres, cortando en un guion; si el resultado está reservado o en uso, agrega `-2`, `-3`, … Un nombre sin letras ni números responde 400. La lista de reservados (`www`, `api`, `app`, `admin`, `platform`, `mail`, `static`; [4.5](../../security.md#45-marca-blanca-y-subdominios)) vive en la configuración de la API. Si dos altas chocan en el índice único, se reintenta con el siguiente sufijo.
**Impacto en arquitectura:** tabla `platform_admins`; funciones `create_platform_tenant` (la usa la API) y `create_tenant` (interna); el alta de una academia escribe `audit_logs` desde la base.
**Impacto en documentación:** [4.1 y 4.3](../../security.md) (alta de academias, invitación OWNER), [5.2](../../data-model.md#52-convenciones-de-tablas) (excepción de auditoría), [5.4](../../data-model.md#54-diccionario-de-datos) y [5.6](../../data-model.md#56-valores-de-listas-cerradas) (rol OWNER en invitaciones), catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `SLUG_TAKEN`; `docs/testing.md` (columna `email_confirmed_at` en la base de pruebas).
