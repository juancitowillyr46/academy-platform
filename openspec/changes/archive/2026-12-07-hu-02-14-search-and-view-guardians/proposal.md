Historia: [docs/backlog/epic-02-players-guardians/hu-02-14-search-and-view-guardians.md](../../../docs/backlog/epic-02-players-guardians/hu-02-14-search-and-view-guardians.md)

# Proposal: HU-02.14 Buscar y ver acudientes

## Why

Hoy no hay forma de buscar a un acudiente ni de ver su ficha. Tampoco se sabe si ya está registrado antes de agregarlo, y entonces se pide de nuevo su nombre y su celular.

## What Changes

- **API, dos rutas nuevas de lectura:**
  - `GET /guardians`: búsqueda paginada por nombre o documento, más la búsqueda exacta por tipo y número, que solo pueden usar OWNER, ADMIN y STAFF;
  - `GET /guardians/{guardianId}`: contacto y jugadores a cargo.
- **API, ficha del jugador:** `GET /players/{playerId}` agrega `guardians[].receivesNotifications`.
- **VIEWER:** sin documento, celular ni correo de los acudientes. Un acudiente borrado o de otra academia responde 404.
- **Móvil:**
  - Buscar muestra también los acudientes;
  - la ficha del acudiente (boceto 10) se abre desde Buscar y desde «Ver ficha» (boceto 7b);
  - agregar acudiente (boceto 9) muestra «Ya está registrado, se usan sus datos».
- **Tras la prueba en el celular (2026-12-07):** la lista de acudientes agrega `firstName`, `lastName` y `players` (nombre y parentesco), y la fila dice «Mamá de Tomás y Sofía». Expone nombres de menores en una lista, también a VIEWER, que ya los ve en la ficha del acudiente.
- Sin tablas ni migración.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `players`: búsqueda y ficha de acudientes, y los avisos de cada acudiente en la ficha del jugador.
- `mobile-players`: acudientes en Buscar, la ficha del acudiente y «Ya está registrado».

## Impact

- **Módulo `People`:**
  - slices nuevos `SearchGuardians` y `GetGuardian`;
  - `GetPlayer`: `PlayerGuardian` agrega `ReceivesNotifications`.
- **Contrato:** `openapi/v1.json` y `packages/api-client` regenerados.
- **Móvil:**
  - `features/players`: Buscar, `guardian-screen` (ruta `guardians/[guardianId]`), acciones del acudiente y `add-guardian-screen`;
  - una sola consulta de búsqueda por cada pantalla.
- **Documentación:** 5.4 (sin cambios de tablas) y 3.5.
- **Delicada** (rutas nuevas con datos personales): revisión del Product Owner en el PR.
