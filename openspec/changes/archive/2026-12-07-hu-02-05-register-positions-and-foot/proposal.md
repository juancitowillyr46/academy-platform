Historia: [docs/backlog/epic-02-players-guardians/hu-02-05-register-positions-and-foot.md](../../../docs/backlog/epic-02-players-guardians/hu-02-05-register-positions-and-foot.md)

# Proposal: HU-02.05 Registrar posiciones y pie dominante

## Why

Para armar grupos y partidos, la academia necesita el perfil de juego de cada jugador: la posición principal, las otras en las que juega y el pie dominante. Hoy `players.dominant_foot` existe pero no se puede cambiar, y la tabla `player_positions` no existe.

## What Changes

- **Base de datos:**
  - tabla `player_positions` con RLS: leen los miembros activos, escriben OWNER y ADMIN;
  - borrado real, porque es una relación pura;
  - `app_api` recibe `DELETE` sobre esa tabla, la segunda excepción después de `guardian_links`.
- **API, `PATCH /players/{playerId}`** (slice `UpdatePlayer` de HU-02.19):
  - acepta `primaryPosition`, `otherPositions` y `dominantFoot`;
  - las posiciones van juntas y reemplazan las anteriores.
- **API, ficha:** `GET /players/{playerId}` agrega `dominantFoot`, `primaryPosition` y `otherPositions`, para todos los roles.
- **Móvil:**
  - «Posición» y «Pie dominante» en «Datos del jugador»;
  - en el boceto 8b, «Posición principal», «También juega de» (selección múltiple con «Listo») y «Pie dominante».

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `players`: posiciones y pie dominante.
- `database-rls`: RLS de `player_positions` y su permiso de borrado.
- `mobile-players`: posición y pie en la ficha y en el boceto 8b; selección múltiple en la hoja de opciones.

## Impact

- **Módulo `People`:**
  - entidad `PlayerPosition` y enum `PlayerPosition` (`Goalkeeper`, `Defender`, `Midfielder`, `Forward`);
  - `UpdatePlayer` y `GetPlayer`.
- **Base de datos:**
  - migración de la tabla, sus índices y el `check`;
  - `database/policies/player_positions.sql`;
  - el permiso `DELETE`.
- **Pruebas que cambian:** `DatabasePrivilegesTests`, por la nueva excepción de `DELETE`.
- **Contrato:** `openapi/v1.json` y `packages/api-client` regenerados.
- **Móvil:** la ficha, `player-data-screen` y `PickerSheet` con `multiple`.
- **Documentación:** 5.4 (RLS de `player_positions`) y 5.2 (la excepción de `DELETE`).
- **Delicada** (tabla nueva con RLS): revisión del Product Owner en el PR.
