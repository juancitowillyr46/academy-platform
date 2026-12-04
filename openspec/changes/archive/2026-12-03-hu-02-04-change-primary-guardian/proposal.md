Historia: docs/backlog/epic-02-players-guardians/hu-02-04-change-primary-guardian.md

## Why

HU-02.04 Cambiar el acudiente principal: owner o admin cambian quién es el principal, para que los nuevos cobros salgan a su nombre.

## What Changes

- `PATCH /players/{playerId}/guardians/{guardianId}` (OWNER, ADMIN): cambia el principal, el parentesco y los avisos.
- La base permite modificar vínculos solo a OWNER y ADMIN.
- El historial de un cambio incluye los ids cuando la tabla tiene una clave de varias columnas. Hoy no los guarda.
- Fuera de alcance: cobros (HU-04.03, HU-04.04, HU-04.05), quitar vínculos (HU-02.09), contacto de emergencia.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `players`: cambiar el acudiente principal y los datos del vínculo.
- `audit-soft-delete`: los cambios con clave de varias columnas guardan sus ids.

## Impact

- Módulo People: slice `ChangeGuardianLink`.
- Código común: `AuditSaveChangesInterceptor`.
- Tabla `guardian_links`: una política nueva, por migración. Sin cambios de columnas.
- Docs: `data-model.md` 5.4.
- Contrato: `apps/api/openapi/v1.json` gana una operación.
