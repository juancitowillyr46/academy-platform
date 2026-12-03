# HU-01.05 Deshabilitar o reactivar un miembro
MVP · S · Depende de: HU-01.04

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-01-05-disable-or-reactivate-member

**Descripción:** como owner, quiero quitarle o devolverle el acceso a un miembro, para controlar quién ve la academia.

**Criterios de aceptación**
1. `[Int]` Dado un owner, cuando cambia un miembro a DISABLED, entonces ese miembro recibe 404 al entrar a la academia; su cuenta de Auth no se toca.
2. `[Int]` Dado el único owner activo, cuando se deshabilita, entonces responde 409 `LAST_OWNER` y no cambia nada; la base también lo impide. Si hay otro owner activo, puede deshabilitarse a sí mismo o al otro.
3. `[Int]` Dado el cambio, entonces queda en `audit_logs`; si el estado ya era el pedido, responde 200 sin cambios ni historial.
4. `[Int]` Dado un owner o admin, cuando lista los miembros, entonces recibe la lista paginada con nombre y correo, activos y deshabilitados; STAFF y VIEWER reciben 403 `INSUFFICIENT_ROLE`.
5. `[Int]` Dado un ADMIN, STAFF o VIEWER, cuando cambia el estado de un miembro, entonces responde 403 `INSUFFICIENT_ROLE` y la base también lo impide.
6. `[Int]` Dado un miembro DISABLED, cuando el owner lo reactiva, entonces vuelve a entrar con su mismo rol.
7. `[Int]` Dado un owner de la academia A, entonces no ve ni cambia miembros de B → 404. La función de nombres y correos solo responde sobre la academia de la sesión, y no la ejecutan `anon` ni `authenticated`.
8. `[Int]` Dados dos owners que se deshabilitan a la vez, entonces uno responde 200, el otro 409 `LAST_OWNER`, y queda un owner activo.
9. `[Int]` Dada una membresía, entonces la base impide cambiar su `user_id` y su `tenant_id`.
10. `[Int]` Dado un estado desconocido o ausente, entonces responde 400 `VALIDATION_ERROR`.
11. `[Int]` Dado un miembro sin `profiles`, entonces aparece en la lista con `fullName` en null.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/members` (OWNER, ADMIN) → 200, lista paginada `{ id, fullName, email, role, status, joinedAt }`, por fecha de ingreso
- `PATCH /api/v1/tenants/{tenantId}/members/{memberId}` (OWNER) → 200, `{ id, status }`
- Petición: `{ status }` (`ACTIVE`, `DISABLED`)
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND` · 409 `LAST_OWNER`

**Notas técnicas:** RLS no deja leer el perfil ni el correo de otros: una función de solo lectura los da a OWNER y ADMIN. Un trigger en `tenant_members` protege al último owner y la identidad de la membresía; la política de cambio pasa a ser solo de OWNER. El perfil de un usuario nuevo lo creará el registro (HU-10.03).
**Impacto en arquitectura:** función `tenant_member_identities`; trigger `guard_tenant_member`; política `tenant_members_update`.
**Impacto en documentación:** [4.3](../../security.md) (quitar acceso), [5.4](../../data-model.md) (`tenant_members`, `profiles`), catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `LAST_OWNER`; [pendientes](../../open-questions.md) (`profiles` pasa a HU-10.03).
