Historia: [docs/backlog/epic-02-players-guardians/hu-02-19-player-screens-design-adjustments.md](../../../docs/backlog/epic-02-players-guardians/hu-02-19-player-screens-design-adjustments.md)

# Proposal: HU-02.19 Ajustes de diseño de las pantallas de jugadores

## Why

La prueba en el celular de HU-02.15 y HU-02.16 dejó ajustes de diseño, aprobados en los bocetos del flujo 31 (4, 5, 7, 8, 8b, 11b y 20). Además, la fecha de ingreso a la academia se guarda pero no se ve ni se corrige.

## What Changes

- **API:**
  - `GET /players/{playerId}` agrega `joinedAt`;
  - `PATCH /players/{playerId}` acepta `joinedAt` además de `status`, los dos opcionales y al menos uno.
- **Móvil:**
  - Buscar sin «Cancelar», sin aviso en las filas y con el filtro «Sin autorización»;
  - ficha en dos secciones con «Sin registrar»;
  - «Editar» por sección: boceto 8 para datos personales y boceto 8b (nuevo) para la fecha de ingreso y el estado; «Más» queda solo con «Borrar»;
  - hoja de opciones compartida, con buscador cuando hay más de 10 opciones, en vez de pastillas;
  - « *» y su nota en vez de «(opcional)», también en «Datos legales»;
  - notas seguidas bajo un solo ícono.
- **Tras la prueba en el celular (2026-12-07):** inicio sin aviso de autorización; fila de jugador «11 años (2015)» con etiqueta solo si no está activo; celular «300 5550101»; documento con puntos solo al consultar; fecha de nacimiento DD/MM/AAAA en el campo; letras solo con dos o más iniciales; las demás fechas DD/MM/AAAA; bandera, ícono de WhatsApp y «Apellidos, Nombres» (`GET /players` agrega `firstName` y `lastName`).
- Sin tablas ni migración: `players.joined_at` ya existe.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `players`: la ficha trae `joinedAt` y se puede corregir; el estado deja de ser obligatorio en el PATCH.
- `mobile-academy`: las fechas de Miembros pasan a DD/MM/AAAA.
- `mobile-players`: inicio, Buscar, ficha, acciones, editar por sección y diseño de los formularios.

## Impact

- Módulo `People`: `GetPlayer` y el slice `ChangePlayerStatus`, que pasa a llamarse `UpdatePlayer`. Contrato: `openapi/v1.json` y `packages/api-client` regenerados.
- Móvil:
  - `features/players`: Buscar, la ficha, las acciones y la pantalla nueva de datos del jugador (ruta `players/[playerId]/player-data`);
  - `PickerSheet` pasa a `src/shared/ui/picker-sheet` y lo usan también los formularios de `features/academy`;
  - `choice-field` deja de usarse en los formularios.
- Pruebas: integración para los criterios 4 y 5; revisión manual en el celular para el resto.
- Documentación: 6.5 y 3.5.
