Historia: docs/backlog/epic-00-api-foundations/hu-00-05-database-rls.md

## Why

HU-00.05 Seguridad en la base: RLS (barreras B1 y B5): que la base de datos proteja los datos aunque la aplicación falle, para tener defensa en profundidad. Hoy las siete tablas del núcleo tienen RLS activo y ninguna política: `app_api` no ve filas y la API solo puede leer la membresía con `resolve_tenant_access`.

## What Changes

- **B5:** funciones `is_member` y `has_role` (`security definer`, `stable`, `search_path = ''`) y políticas por operación (`select`/`insert`/`update`/`delete`) en las siete tablas del núcleo. Toda política de datos de academia exige membresía `ACTIVE` del usuario de la sesión (`auth.uid()`) **y** que `tenant_id` sea la academia de la ruta (`app.tenant_id`); `update`/`delete` llevan `using` y `with check`.
- **Sesión por conexión:** un interceptor de conexión de EF Core fija `request.jwt.claims` (con el `sub` del usuario autenticado) y `app.tenant_id` cada vez que se abre una conexión y los borra al cerrarla (ver design.md).
- **`resolve_tenant_access(p_tenant_id)`** deja de recibir `p_user_id`: usa `auth.uid()`. El filtro de ruta (B3) se ajusta.
- **B1:** RLS activo en todas las tablas de `public`; la *anon key* no lee nada por `/rest/v1`.
- Sin endpoints nuevos: `v1.json` no cambia.

## Capabilities

### New Capabilities
- `database-rls`: RLS y políticas del núcleo (B1, B5), sesión de la base por petición y funciones auxiliares.

## Impact

- Base: `database/functions/` (`is_member`, `has_role`, `resolve_tenant_access` nueva firma), `database/policies/*.sql` (una por tabla), `database/roles/app_api.sql` (grants de las funciones); una migración EF `AddRlsPolicies` que los aplica desde recursos embebidos. Sin tablas nuevas.
- Código: `Shared.Infrastructure` (interceptor de conexión, ajuste de `TenantRouteFilter` y del registro en `AddDatabase`); pruebas `[Int]` y `[E2E]`.
- Docs: `docs/security.md` 4.1 (B3 ya no depende de la función "sin políticas"; B5 y la decisión de `set role`), `docs/architecture.md` (árbol de `database/`), comentarios de `core-database`.
