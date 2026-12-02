## Decisiones

- **Interceptor separado** `AuditSaveChangesInterceptor` (Shared.Infrastructure), registrado después del de tenant: el de tenant valida y asigna `TenantId`; el de auditoría llena `*_by/*_at`, convierte `Deleted` en `Modified` con `deleted_at/by` para `ISoftDeletable`, y añade filas `AuditLog` al mismo `SaveChanges` (misma transacción). Sin abstracciones nuevas: dos interceptores de EF Core, uno por responsabilidad.
- **Escritura en audit_logs**: la política `audit_logs_insert` de HU-00.05 ya permite insertar a `app_api` con `tenant_id = app.tenant_id` y membresía; no hace falta función `security definer`. `AuditLog` pasa de `Tenancy` a `Shared.Infrastructure/Persistence` para que el interceptor lo use sin referenciar un módulo (misma tabla, sin cambio de esquema).
- **Antes/después**: solo propiedades modificadas (UPDATE), todas las del alta (CREATE) o las originales (DELETE), por nombre de columna `snake_case`.
- **Filtros con nombre**: `Tenant` y `SoftDelete` (`HasQueryFilter("SoftDelete", e => e.DeletedAt == null)`) por convención de modelo sobre `ISoftDeletable`; `IgnoreQueryFilters(["SoftDelete"])` es lo único permitido.
- **Base**: migración `revoke delete on all tables ... from app_api` + `alter default privileges ... revoke delete` (idempotente; hoy ya no lo tiene). Las relaciones puras (`guardian_links`, `package_items`, `player_positions`) recibirán `grant delete` en la historia de su tabla.
- **Índices únicos parciales**: convención `where deleted_at is null`; se cubre con la prueba usando una tabla de prueba.
- Sin endpoints: `v1.json` no cambia.

## Decisiones del Product Owner

- `AuditLog` y sus enums pasan a `Shared.Infrastructure/Persistence` (FK a `tenants` declarada por Tenancy) y `AuditLog` es `ITenantEntity`: el interceptor de auditoría va antes que el de tenant, que le asigna el `TenantId`.
- `created_by`/`updated_by` se manejan por nombre (propiedades reales o sombra) con el marcador `IAuditable`; `tenants` y `profiles` solo auditan columnas.
- El worker no tiene sesión de usuario: la RLS exige membresía, así que la prueba de `SYSTEM` simula la membresía y la vía real del worker queda en el pendiente "Worker y RLS" (HU-04.05).
- Regla [Arq] `AuditRules`: solo el interceptor crea `AuditLog`.
- El historial no cubre `ExecuteUpdate`/`ExecuteDelete` (no pasan por `SaveChanges`); la base ya impide el borrado físico.

## Pruebas

Una por escenario, todas `[Int]` con Testcontainers y una entidad de prueba `ISoftDeletable`/`IAuditable` en un contexto de prueba; la de `DELETE` físico se ejecuta contra una tabla financiera/legal real del núcleo.
