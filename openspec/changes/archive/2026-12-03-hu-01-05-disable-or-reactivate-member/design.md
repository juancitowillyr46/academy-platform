## Context

Comprobado en Supabase local: un OWNER solo ve su propio perfil y no lee correos; la base le deja deshabilitarse y cambiar el `user_id` de una membresía; un ADMIN puede cambiar a un STAFF, pero no a un OWNER; un STAFF no cambia nada. Sin comprobar: la API, dos cambios simultáneos (criterio 8) y que el historial se escriba cuando un owner se deshabilita a sí mismo (criterio 2).

## Goals / Non-Goals

**Goals:** que el owner controle el acceso y que la academia nunca quede sin owner activo.

**Non-Goals:** cambiar roles, filtros, crear `profiles`.

## Contrato

- `GET /api/v1/tenants/{tenantId}/members?page&pageSize` (Bearer; OWNER, ADMIN) → 200, página de `{ id, fullName, email, role, status, joinedAt }`. 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND`.
- `PATCH /api/v1/tenants/{tenantId}/members/{memberId}` (Bearer; OWNER), `{ status }` → 200 `{ id, status }`. 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND` · 409 `LAST_OWNER`.

## Decisions

- **Lista:** EF cuenta y pagina (filtro `Tenant` y RLS), por `joined_at` e `id`. La función `tenant_member_identities(p_user_ids uuid[])` da nombre y correo.
- **Función:** `security definer`, `stable`, `search_path = ''`, solo la ejecuta `app_api`. La academia sale de `app.tenant_id`; solo responde a OWNER y ADMIN, y solo sobre miembros de esa academia. Alternativa descartada: abrir las políticas de `profiles`.
- **Cambio:** lo hace EF y lo audita el interceptor. Si el estado no cambia, no hay escritura.
- **Último owner:** trigger `guard_tenant_member` (`before update`, `security definer`). Si un OWNER activo deja de serlo, bloquea la fila de la academia y busca otro OWNER activo; si no hay, lanza el SQLSTATE `AP001`, que la API traduce a 409. El bloqueo ordena los cambios simultáneos. Alternativa descartada: revisarlo solo en la API, porque dos peticiones a la vez la pasarían.
- **Identidad:** el mismo trigger rechaza (`AP002`) cambiar `user_id` o `tenant_id`.
- **Política:** `tenant_members_update` exige OWNER. Hoy ningún caso de uso cambia membresías como ADMIN.

## Archivos

- `Modules/Tenancy/Features/ListMembers/*`, `Features/ChangeMemberStatus/*`, `TenancyModule.cs`.
- `database/functions/tenant_member_identities.sql`, `database/functions/guard_tenant_member.sql`, `database/policies/tenant_members.sql`, `database/roles/app_api.sql`, `RawSqlRules.cs`.

## Migration Plan

Una migración `AddMemberManagement` con función, trigger y política; `Down` los quita y devuelve la política anterior. Después se ejecuta `roles/app_api.sql`.

## Risks / Trade-offs

- [Usuario nuevo sin nombre] → `fullName` en null hasta HU-10.03.
- [Un owner que se deshabilita pierde el acceso al instante] → solo si hay otro owner, que puede reactivarlo.
- [El trigger también frena correcciones a mano] → es lo buscado.
