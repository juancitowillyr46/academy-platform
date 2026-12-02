## 1. Pruebas primero
- [ ] 1.1 `[Int]` columnas de auditoría (alta y cambio)
- [ ] 1.2 `[Int]` `audit_logs` de alta/cambio/borrado, usuario y SYSTEM
- [ ] 1.3 `[Int]` aislamiento de `audit_logs` entre academias
- [ ] 1.4 `[Int]` `Remove()` → borrado lógico y 404
- [ ] 1.5 `[Int]` `IgnoreQueryFilters(["SoftDelete"])` no cruza academias
- [ ] 1.6 `[Int]` `DELETE` físico rechazado con `app_api`

## 2. Código
- [ ] 2.1 `IAuditable`, `ISoftDeletable`; mover `AuditLog` a Shared.Infrastructure
- [ ] 2.2 `AuditSaveChangesInterceptor` y registro; filtro `SoftDelete` por convención
- [ ] 2.3 Migración `revoke delete`

## 3. Cierre
- [ ] 3.1 Regenerar `apps/api/openapi/v1.json`
- [ ] 3.2 Aplicar impactos en `docs/` (5.2, 5.4, 5.5)
- [ ] 3.3 Marcar la historia como Hecha en la tabla de su épica
- [ ] 3.4 `openspec validate --strict`
