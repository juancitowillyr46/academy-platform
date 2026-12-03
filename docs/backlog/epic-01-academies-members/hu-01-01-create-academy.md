# HU-01.01 Crear academia con su owner
MVP · M · Depende de: HU-00.01 a HU-00.07, HU-00.10

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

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
