Historia: docs/backlog/epic-02-players-guardians/hu-02-11-delete-person.md

## Why

HU-02.11 Borrar un jugador o un acudiente: owner o admin borran a quien se registró por error, para que no aparezca en la academia.

## What Changes

- `DELETE /players/{playerId}` y `DELETE /guardians/{guardianId}` (OWNER, ADMIN) → 204. Borrado lógico de la persona completa.
- Al borrar un jugador se quitan sus vínculos, y cada acudiente que queda sin jugadores se borra con él (salvo que sea jugador o tenga autorizaciones vigentes).
- 409 si hay autorizaciones vigentes, si el acudiente sigue vinculado o si la persona tiene el otro rol.
- La base deja modificar acudientes solo a OWNER y ADMIN (hoy nadie puede).
- Vincular un acudiente (HU-02.03) pasa a transacción serializable para no chocar con un borrado.
- Fuera de alcance: recuperar lo borrado; deudas y pagos (criterios agregados a HU-04.03 y HU-05.01).

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `players`: borrar un jugador o un acudiente.

## Impact

- Módulo People: slices `DeletePlayer` y `DeleteGuardian`; `LinkGuardianHandler` serializable.
- Tabla `guardians`: política `guardians_update` por migración; sin cambios de columnas.
- Docs: `conventions.md` 6.2 (códigos) y `data-model.md` 5.4 (`guardians`).
- Contrato: `apps/api/openapi/v1.json` gana dos operaciones.
