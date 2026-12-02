## 1. Pruebas primero
- [x] 1.1 `[Int]` columnas de auditoría (alta y cambio)
- [x] 1.2 `[Int]` `audit_logs` de alta/cambio/borrado, usuario y SYSTEM
- [x] 1.3 `[Int]` aislamiento de `audit_logs` entre academias
- [x] 1.4 `[Int]` `Remove()` → borrado lógico y 404
- [x] 1.5 `[Int]` `IgnoreQueryFilters(["SoftDelete"])` no cruza academias
- [x] 1.7 `[Arq]` solo el interceptor crea `AuditLog`
- [x] 1.6 `[Int]` `DELETE` físico rechazado con `app_api`

## 2. Código
- [x] 2.1 `IAuditable`, `ISoftDeletable`; mover `AuditLog` a Shared.Infrastructure
- [x] 2.2 `AuditSaveChangesInterceptor` y registro; filtro `SoftDelete` por convención
- [x] 2.3 Migración `revoke delete`

## 3. Cierre
- [x] 3.1 Regenerar `apps/api/openapi/v1.json`
- [x] 3.2 Aplicar impactos en `docs/` (5.2, 5.4, 5.5)
- [x] 3.3 (lo hace el orquestador: la tabla de estados no se toca aquí)
- [x] 3.4 `openspec validate --strict`
