Historia: [docs/backlog/epic-02-players-guardians/hu-02-15-search-and-player-file-screens.md](../../../docs/backlog/epic-02-players-guardians/hu-02-15-search-and-player-file-screens.md)

# Proposal: HU-02.15 Pantallas de inicio, buscar y ficha del jugador

## Why

El miembro de la academia necesita buscar a un jugador desde el celular y ver su ficha con sus acudientes, para atender rápido a una familia en la cancha. Hoy la app solo muestra el nombre de la academia. La API ya busca y muestra jugadores (HU-02.08) y cambia, quita y borra (HU-02.04, HU-02.09, HU-02.11), pero no dice qué jugadores no tienen autorización de datos ni calcula la edad.

## What Changes

- **API** (`GET /players`):
  - agrega `age` (años cumplidos hoy en la zona horaria de la academia) y `hasActiveConsent` (autorización GENERAL sin revocar; `null` para VIEWER) a cada jugador;
  - agrega el filtro `withoutConsent=true`; si lo pide un VIEWER responde 403 `INSUFFICIENT_ROLE`.
- **API** (`GET /players/{playerId}`): agrega `age`.
- **Móvil**:
  - Barra inferior con Inicio y Buscar.
  - Inicio: jugadores activos, el aviso «N jugadores sin autorización de datos» (activos; no para VIEWER) y Buscar. «Cambiar de academia» y «Salir» se quedan ahí hasta HU-01.11.
  - Buscar: por nombre o documento, Activos/Todos, filtro «sin autorización» desde el aviso, carga al bajar.
  - Ficha: datos del jugador y acudientes, con llamar y WhatsApp.
  - Menú «Más» para OWNER y ADMIN: hacer principal, quitar acudiente y borrar jugador, con confirmación.
  - Estados de carga, vacío y error; claro y oscuro; mensajes de `packages/domain`.
- Sin botones hacia pantallas que no existen: Inscribir (HU-02.17), Corregir datos (HU-02.16), Cobros (EP-05), Academia (HU-01.11).
- Sin tablas ni migración.

## Capabilities

### New Capabilities
- `mobile-players`: las pantallas del móvil para ver jugadores: inicio, buscar, ficha y sus acciones.

### Modified Capabilities
- `players`: la búsqueda trae la edad y si hay autorización vigente, y filtra a los que no la tienen; la ficha trae la edad.

## Impact

- Módulo `People`: `SearchPlayers` (respuesta, filtro, rol) y `GetPlayer` (edad), con `IAcademyClock` de `Tenancy.Contracts`, como ya hacen otros slices.
- Contrato: `apps/api/openapi/v1.json` y `packages/api-client` regenerados.
- Móvil: `app/(app)/` con pestañas y la ruta de la ficha; `src/features/home` y `src/features/players` nuevo.
- Pruebas: integración para la API; revisión manual en el celular para las pantallas (6.3).
- Documentación: [3.5](../../../docs/architecture.md#35-reparto-de-funcionalidades-móvil-y-web) (pantallas construidas).
- Delicada (datos de menores y autorización): necesita la revisión del Product Owner en el PR.
