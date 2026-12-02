# HU-00.04 Contexto del tenant y filtro global (barreras B3 y B4)
MVP · M · Depende de: HU-00.03

Épica: [EP-00](README.md) · Estado: ver la tabla de la épica

**Descripción:** que cada petición trabaje solo con la academia validada, para que ningún usuario vea ni modifique datos de otra.

**Criterios de aceptación**
1. `[Int]` Dado un `tenantId` en la ruta: miembro ACTIVE de tenant ACTIVE → continúa; no miembro, miembro DISABLED o tenant inexistente → 404 `RESOURCE_NOT_FOUND` (indistinguibles); tenant SUSPENDED → 403 `TENANT_SUSPENDED`.
2. `[Int]` Dadas dos academias con datos, cuando un miembro de A lista o pide por id un registro de B, entonces solo recibe filas de A y 404 para B.
3. `[Int]` Dado un request manipulado con un campo `tenantId` de otra academia, cuando creo un registro, entonces el campo se ignora y el registro queda en la academia de la ruta.
4. `[Unit]` Dado el interceptor de `SaveChanges`, cuando se crea una entidad, entonces asigna `TenantId` desde `ITenantContext`; si `TenantId` cambia al modificar, lanza error.

**Contrato:** regla para todos los endpoints de academia: `/api/v1/tenants/{tenantId}/...`; los requests no tienen `tenantId`.
**Notas técnicas:** `IgnoreQueryFilters()` solo en el filtro de membresía.
**Impacto en arquitectura:** —
**Impacto en documentación:** —
Cambio: openspec/changes/hu-00-04-tenant-context-and-global-filter
