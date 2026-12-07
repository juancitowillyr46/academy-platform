Historia: [docs/backlog/epic-01-academies-members/hu-01-10-edit-academy-name.md](../../../docs/backlog/epic-01-academies-members/hu-01-10-edit-academy-name.md)

# Proposal: HU-01.10 Cambiar el nombre de la academia

## Why

El owner necesita corregir el nombre de su academia desde el celular, para que su equipo y los acudientes lo vean bien escrito sin pedírselo a la plataforma. Hoy ninguna ruta lee ni cambia la academia, y la base no deja cambiar `tenants`.

## What Changes

- **API**:
  - `GET /api/v1/tenants/{tenantId}` (OWNER, ADMIN): `id`, `name`, `slug`, `timezone`, `currency`.
  - `PATCH /api/v1/tenants/{tenantId}` (OWNER): cambia solo el nombre.
- **Base de datos**:
  - política `tenants_update`, solo para el OWNER de la academia de la ruta;
  - `app_api` pierde el `UPDATE` de la tabla `tenants` y lo recupera solo en `name`, `updated_at` y `updated_by`.
- **Nombre visible opcional**: `tenant_branding.display_name` admite `null`; sin él, la app muestra el nombre de la academia. La semilla local deja de ponerlo (decisión del Product Owner, 2026-12-06).
- **Historial**: el interceptor de auditoría registra los cambios de `tenants` en `audit_logs`, con `tenant_id` igual al `id` de la academia (decisión del Product Owner, 2026-12-06).
- **Móvil**:
  - pantalla «Datos de la academia» (boceto 19), con el nombre editable para el owner y «Lo cambia soporte»: zona horaria, moneda y dirección web;
  - su fila en «Tu academia» de la pestaña Academia (HU-01.11).

## Capabilities

### New Capabilities
- `academy-details`: leer los datos de la academia y cambiar su nombre, con sus permisos en la API y en la base.

### Modified Capabilities
- `mobile-academy`: agrega la pantalla «Datos de la academia» (la crea HU-01.11).

## Impact

- Módulo `Tenancy`: slices nuevos `GetTenant` y `RenameTenant`.
- `Shared.Infrastructure`: el interceptor de auditoría también registra `tenants`.
- `database/`: `policies/tenants.sql` y `roles/app_api.sql`, más una migración que los aplica.
- Contrato: `apps/api/openapi/v1.json` y `packages/api-client` regenerados.
- Móvil: `app/(app)/academy/details.tsx` y `src/features/academy/`.
- Documentación:
  - [5.2 y 5.4](../../../docs/data-model.md): `tenants` con historial y política de cambio;
  - [4.3](../../../docs/security.md#43-usuarios-tenants-y-membresías): permisos de columna de `app_api`.
- **Delicada (permisos):** el Product Owner revisa el PR.
