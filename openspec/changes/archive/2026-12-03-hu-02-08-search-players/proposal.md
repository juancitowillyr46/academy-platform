Historia: docs/backlog/epic-02-players-guardians/hu-02-08-search-players.md

## Why

HU-02.08 Buscar y ver jugadores: un miembro busca un jugador y ve su ficha resumida, para encontrarlo rápido en la cancha.

## What Changes

- `GET /players` (búsqueda, estado y páginas) y `GET /players/{playerId}`.
- Función `normalize_search` en la base: minúsculas y sin tildes.
- Fuera de alcance: saldos reales (EP-05), editar jugadores, ocultar columnas al VIEWER en la base.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities
- `players`: se agregan la búsqueda y la ficha.

## Impact

- Módulo People: slices `SearchPlayers` y `GetPlayer`.
- `Shared.Infrastructure`: la función de base usable desde EF.
- Base: una migración con la función y su permiso para `app_api`. Sin tablas nuevas.
- Docs: `security.md` 4.4, `data-model.md` 5.4.
- Contrato: `apps/api/openapi/v1.json` gana dos operaciones.
