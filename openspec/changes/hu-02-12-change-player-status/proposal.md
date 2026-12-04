Historia: docs/backlog/epic-02-players-guardians/hu-02-12-change-player-status.md

## Why

HU-02.12 Cambiar el estado de un jugador: owner o admin marcan a un jugador como activo, inactivo o graduado, para distinguir a quienes siguen en la academia.

## What Changes

- `PATCH /players/{playerId}` (OWNER, ADMIN) con `{ status }`: cualquier cambio de estado está permitido.
- La base deja modificar jugadores solo a OWNER y ADMIN (hoy nadie puede).
- Fuera de alcance: inscripciones y mensualidades (criterios agregados a HU-04.03 y HU-04.05), fecha de salida.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `players`: cambiar el estado de un jugador.

## Impact

- Módulo People: slice `ChangePlayerStatus`.
- Tabla `players`: política `players_update` por migración; sin cambios de columnas.
- Docs: `data-model.md` 5.4.
- Contrato: `apps/api/openapi/v1.json` gana una operación.
