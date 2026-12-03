Historia: docs/backlog/epic-01-academies-members/hu-01-02-list-my-academies.md

## Why

HU-01.02 Ver mis academias: el usuario debe ver las academias a las que pertenece para entrar a la que necesita. Hoy la base exige la academia de la ruta, y aquí todavía no se conoce.

## What Changes

- `GET /api/v1/me/tenants` para cualquier usuario con sesión.
- Función `list_my_tenants` en la base, acotada al usuario de la sesión.
- Un archivo más en la lista de SQL directo permitido.
- Fuera de alcance: crear la marca (HU-08.01), el archivo del logo y el mensaje del móvil para academias suspendidas.

## Capabilities

### New Capabilities
- `my-academies`: lista de las academias activas del usuario, con su rol y su marca.

### Modified Capabilities
- `audit-soft-delete`: archivo permitido con SQL directo, de solo lectura.

## Impact

- Módulos: Tenancy (slice `ListMyTenants`).
- Base: una migración con la función; `database/roles/app_api.sql`. Sin tablas ni políticas nuevas.
- Docs: `conventions.md` 6.2, `security.md` 4.1.
- Contrato: `apps/api/openapi/v1.json` gana una operación.
