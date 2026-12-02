Historia: docs/backlog/epic-00-api-foundations/hu-00-10-audit-and-soft-delete.md

## Why

HU-00.10 Auditoría y borrado lógico: registrar automáticamente quién crea, modifica y borra cada registro y aplicar el borrado lógico de forma uniforme, para tener trazabilidad sin código repetido en cada funcionalidad.

## What Changes

- Interfaces `IAuditable` e `ISoftDeletable`; un interceptor de `SaveChanges` de auditoría (separado del de tenant, ADR 0023) llena `created_at/by` y `updated_at/by` desde `ICurrentUser` y escribe en `audit_logs` cada alta, cambio y borrado de las tablas del tenant con los campos antes/después (`actor_type = SYSTEM` si no hay usuario).
- Filtro global con nombre `SoftDelete`, separado de `Tenant`; `Remove()` se convierte en `deleted_at`/`deleted_by`; solo se puede apagar `IgnoreQueryFilters(["SoftDelete"])`.
- Barrera en la base: `app_api` sin `DELETE` en tablas con borrado lógico, financieras y legales (migración que lo hace explícito y lo cubre con una prueba).
- Convención de índices únicos parciales `where deleted_at is null`.

## Capabilities

### New Capabilities
- `audit-soft-delete`: auditoría automática y borrado lógico.

## Impact

- Código: `Shared.Contracts` (`IAuditable`, `ISoftDeletable`), `Shared.Infrastructure` (interceptor de auditoría, filtro `SoftDelete`, `AuditLog` movido desde `Tenancy`), registro en `DatabaseConfiguration`.
- Base: migración con `revoke delete` explícito y privilegios por defecto; la política `insert` de `audit_logs` ya existe (HU-00.05).
- Docs: `docs/data-model.md` 5.2, 5.4 (columnas comunes), 5.5; ADR 0023 sin cambios.
