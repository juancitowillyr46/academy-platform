## 1. Tests primero

- [x] 1.1 `[Unit]` Interceptor: crear asigna `TenantId` desde `ITenantContext`; sin tenant lanza; modificar `TenantId` lanza
- [x] 1.2 `[Int]` B3: ACTIVE/ACTIVE continúa; no miembro, DISABLED e inexistente → 404 idénticos; SUSPENDED → 403 `TENANT_SUSPENDED`
- [x] 1.3 `[Int]` Dos academias: lista y por id solo de A; id de B → 404
- [x] 1.4 `[Int]` POST con `tenantId` ajeno en el cuerpo se ignora; queda en la ruta
- [x] 1.5 `[Int]` Aislamiento: A no escribe ni lee B (PUT/POST sobre id de B → 404)

## 2. Código

- [x] 2.1 `ITenantContext` e `ITenantEntity` en `Shared.Contracts`
- [x] 2.2 `database/functions/resolve_tenant_access.sql` y migración que lo aplica (con `grant` a `app_api`)
- [x] 2.3 `TenantContext`, `MapTenantGroup()` y filtro de ruta (B3) en `Shared.Infrastructure/Tenancy/`
- [x] 2.4 Filtro global `Tenant` en `AppDbContext` y `TenantSaveChangesInterceptor`; registro en `AddDatabase`
- [x] 2.5 Entidad/tabla/endpoints de prueba solo en el proyecto de pruebas

## 3. Cierre

- [x] 3.1 Regenerar `apps/api/openapi/v1.json` (se espera sin cambios)
- [x] 3.2 Impactos en docs: `docs/security.md` 4.1 y `docs/architecture.md` (árbol de `database/functions`); texto de `core-database` y comentario de InitialCore (políticas con HU-00.05)
- [x] 3.3 Marcar la historia como Hecha: lo hace el orquestador (tabla de la épica); `openspec validate --strict`
