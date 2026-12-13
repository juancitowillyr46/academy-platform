Historia: [docs/backlog/epic-02-players-guardians/hu-02-23-register-full-enrollment.md](../../../docs/backlog/epic-02-players-guardians/hu-02-23-register-full-enrollment.md)

# Proposal: HU-02.23 Registrar en una sola llamada todos los datos de la inscripción

## Why

La inscripción desde el celular pide datos que el registro no recibe. Guardarlos en varias llamadas puede dejar fichas a medias.

## What Changes

- `POST /players` acepta los datos opcionales del jugador y los guarda en la misma transacción.
- **BREAKING:** el acudiente principal necesita celular. Un adulto con `SELF` sin celular, o un acudiente registrado sin celular, ya no se registra si no se envía.
- `guardian.phone` se acepta con `existingGuardianId`.
- Una persona existente solo completa sus campos vacíos.
- STAFF puede insertar posiciones (decisión del Product Owner al aplicar); cambiarlas y borrarlas sigue siendo de OWNER y ADMIN.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `players`: datos del registro y celular obligatorio del principal.

## Impact

- Módulo `People`, slice `RegisterPlayer`. Tablas `people`, `players`, `player_positions`, `guardians`, `guardian_links`: sin tablas nuevas. Migración que amplía la política de inserción de `player_positions` a STAFF.
- `openapi/v1.json` y `packages/api-client` regenerados.
- Docs: 5.4, 5.5 y la nota de HU-02.01.
- **Delicada** (datos de menores): revisión del Product Owner en el PR.
