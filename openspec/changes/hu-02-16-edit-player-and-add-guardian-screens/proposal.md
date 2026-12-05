Historia: [docs/backlog/epic-02-players-guardians/hu-02-16-edit-player-and-add-guardian-screens.md](../../../docs/backlog/epic-02-players-guardians/hu-02-16-edit-player-and-add-guardian-screens.md)

# Proposal: HU-02.16 Pantallas de corregir datos y agregar acudiente

## Why

El owner o el admin necesita corregir los datos de un jugador y, con su equipo, agregarle un acudiente desde el celular, para mantener la ficha al día sin un computador. La API ya corrige (HU-02.10), cambia el estado (HU-02.12) y vincula acudientes (HU-02.03); faltan las pantallas, y la ficha no trae los nombres y apellidos por separado para llenar el formulario.

## What Changes

- **API:** `GET /players/{playerId}` agrega `firstName` y `lastName`.
- **Móvil, «Corregir datos»** (owner y admin, desde «Más»):
  - nombres, apellidos, tipo y número de documento, fecha de nacimiento (DD/MM/AAAA, teclado numérico) y estado;
  - guarda con `PATCH /people/{personId}` (solo lo que cambió) y, si cambió el estado, `PATCH /players/{playerId}`;
  - vuelve a la ficha con «Datos corregidos».
- **Móvil, «Agregar acudiente»** (owner, admin y staff, desde «Agregar» en los acudientes de la ficha):
  - documento, nombres, apellidos, celular, parentesco y si recibe avisos;
  - `POST /players/{playerId}/guardians`.
- Errores en su campo, sin perder lo escrito; sin barra inferior.
- Sin tablas, sin migración, sin dependencias nuevas.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `players`: la ficha trae los nombres y apellidos por separado.
- `mobile-players`: corregir datos del jugador y agregar un acudiente (la capacidad la crea HU-02.15).

## Impact

- Módulo `People`: `GetPlayer` (respuesta). Contrato: `apps/api/openapi/v1.json` y `packages/api-client` regenerados.
- Móvil: rutas `app/(app)/players/[playerId]/edit` y `.../guardians/new`; pantallas en `src/features/players`; «Más» y la sección Acudientes de la ficha.
- Pruebas: integración para la ficha; revisión manual en el celular para las pantallas (6.3).
- Documentación: —. Delicada (datos de menores): revisión del Product Owner en el PR.
