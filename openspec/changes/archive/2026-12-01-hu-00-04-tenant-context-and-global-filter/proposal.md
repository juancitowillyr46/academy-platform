Historia: docs/backlog/epic-00-api-foundations/hu-00-04-tenant-context-and-global-filter.md

## Why

HU-00.04 Contexto del tenant y filtro global (barreras B3 y B4): que cada petición trabaje solo con la academia validada, para que ningún usuario vea ni modifique datos de otra.

## What Changes

- **B3:** filtro de endpoint para el grupo `/api/v1/tenants/{tenantId}`: resuelve membresía y estado del tenant y publica `ITenantContext` (tenant, miembro, rol). No miembro, miembro `DISABLED` o tenant inexistente → 404 `RESOURCE_NOT_FOUND` indistinguibles; miembro ACTIVE de tenant `SUSPENDED` → 403 `TENANT_SUSPENDED`.
- **B4:** `ITenantEntity` + filtro global de EF Core con nombre `Tenant` para toda entidad de academia + interceptor de `SaveChanges` que asigna `TenantId` desde `ITenantContext` y lanza error si `TenantId` cambia al modificar.
- **Base de datos:** una función `security definer` en `database/functions/` (entregada por una migración) que devuelve la membresía del usuario en una academia, para que `app_api` pueda resolver B3 sin políticas RLS (llegan con HU-00.05).
- Sin endpoints públicos nuevos: `v1.json` no cambia. Las entidades y endpoints de prueba de los criterios 2 y 3 viven solo en el proyecto de pruebas.

## Capabilities

### New Capabilities
- `tenant-isolation`: contexto del tenant por petición (B3), filtro global y protección de `TenantId` (B4).

## Impact

- Código: `Shared.Contracts` (`ITenantContext`, `ITenantEntity`), `Shared.Infrastructure` (filtro de ruta, `TenantContext`, interceptor, filtro global en `AppDbContext`), host (registro), pruebas `[Unit]` e `[Int]`.
- Base: migración con la función `resolve_tenant_access` (sin tablas nuevas) + `database/functions/resolve_tenant_access.sql`.
- Docs: `docs/security.md` 4.1 (B3 usa la función hasta HU-00.05) y `docs/architecture.md` si cita `database/functions`; sin otros impactos.
