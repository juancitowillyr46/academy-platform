# HU-01.05 Deshabilitar o reactivar un miembro
MVP · S · Depende de: HU-01.04

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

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

**Notas de HU-00.05 (revisor de aislamiento):** las políticas RLS de `tenant_members` aíslan por academia, pero dentro de la misma academia no impiden que un OWNER se degrade a sí mismo (lo cubre el criterio `LAST_OWNER`) ni que un ADMIN cambie el `user_id` de una membresía: el caso de uso no debe permitir cambiar `user_id` y conviene una restricción en la base.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `LAST_OWNER`.
