Historia: docs/backlog/epic-01-academies-members/hu-01-01-create-academy.md

## Why

HU-01.01 Crear academia con su owner: el administrador de plataforma debe poder crear una academia para que empiece a usar la plataforma. Hoy la base rechaza el alta: ningún miembro puede crear academias y el administrador no es miembro de ninguna.

## What Changes

- `POST /api/v1/platform/tenants`, solo para administradores de plataforma.
- Tabla `platform_admins` y alta protegida en la base, que repite la comprobación de la API.
- Rol OWNER en las invitaciones; solo el alta de la academia puede crearlas.
- Generador de slug con nombres reservados y sufijos.
- El alta escribe `audit_logs` desde la base: única excepción al interceptor.
- Fuera de alcance: enviar el correo (HU-01.03), aceptar la invitación (HU-01.04) y el autorregistro (HU-01.08).

## Capabilities

### New Capabilities
- `academy-creation`: alta de una academia con su owner por el administrador de plataforma.

### Modified Capabilities
- `audit-soft-delete`: excepción de auditoría para el alta y archivo permitido con SQL directo.
- `database-rls`: un miembro no puede crear ni cambiar invitaciones OWNER.

## Impact

- Módulos: Tenancy (slice `CreateTenant`) y Platform (`platform_admins`, contrato para saber si el usuario es administrador).
- Base: una migración; `database/functions/`, `database/policies/`, `database/roles/app_api.sql` y seed (administrador ficticio).
- Docs: `security.md` 4.1 y 4.3, `data-model.md` 5.2, 5.4 y 5.6, `conventions.md` 6.2, `testing.md`, `CLAUDE.md` (excepción de auditoría).
- Contrato: `apps/api/openapi/v1.json` gana una operación.
