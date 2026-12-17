Historia: [docs/backlog/epic-01-academies-members/hu-01-15-suspend-reactivate-academy.md](../../../docs/backlog/epic-01-academies-members/hu-01-15-suspend-reactivate-academy.md)

# Proposal: HU-01.15 Suspender y reactivar una academia

Quién: **Claude** (API y base). Rama: `hu-01-15-suspend-reactivate-academy`. Depende de HU-01.14. La usan HU-11.08 (web) y HU-01.16 (móvil).

## Why

El operador necesita cortar el acceso de una academia (por ejemplo, por falta de pago) y devolverlo sin borrar ningún dato. Hoy `tenants.status` existe y la API ya responde 403 a sus miembros, pero nada lo cambia.

## What Changes

- `POST /api/v1/platform/tenants/{id}/suspend` `{ reason }` y `.../reactivate`, solo para administradores de plataforma.
- Funciones `suspend_tenant` y `reactivate_tenant`, que escriben el cambio y su auditoría en la misma transacción.
- Dos códigos nuevos: `TENANT_ALREADY_SUSPENDED` y `TENANT_NOT_SUSPENDED`.

## Capabilities

### Modified Capabilities
- `platform-academies` (la crea HU-01.14): suspender y reactivar.

## Impact

- Módulo `Tenancy`: slices `SuspendTenant` y `ReactivateTenant`.
- `database/functions/`, `roles/app_api.sql` y una migración. Sin tablas ni columnas nuevas.
- `v1.json`, `packages/api-client` y `packages/domain` (mensajes).
- Documentación: [4.3](../../../docs/security.md#43-usuarios-tenants-y-membresías), [5.2 y 5.4](../../../docs/data-model.md) (excepción de auditoría), [6.2](../../../docs/conventions.md#62-api-rest) (códigos), `CLAUDE.md` (excepción de auditoría).
- **Delicada (permisos, aislamiento y auditoría):** el Product Owner revisa el PR.
