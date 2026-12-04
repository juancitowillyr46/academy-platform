Historia: docs/backlog/epic-02-players-guardians/hu-02-03-link-additional-guardian.md

## Why

HU-02.03 Vincular un acudiente adicional: owner, admin o staff agregan otro acudiente a un jugador, para que también pueda pagar y recibir avisos.

## What Changes

- `POST /players/{playerId}/guardians` (OWNER, ADMIN, STAFF): guarda la persona, su rol de acudiente y un vínculo secundario, todo o nada.
- Un vínculo repetido responde 409 `GUARDIAN_ALREADY_LINKED`.
- Fuera de alcance: cambiar el principal (HU-02.04), quitar vínculos (HU-02.09), editar personas, que un adulto se agregue como su propio acudiente.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `players`: vincular acudientes adicionales.

## Impact

- Módulo People: slice `LinkGuardian`.
- Tablas `people`, `guardians` y `guardian_links`: sin migración.
- Docs: `conventions.md` 6.2.
- Contrato: `apps/api/openapi/v1.json` gana una operación.
