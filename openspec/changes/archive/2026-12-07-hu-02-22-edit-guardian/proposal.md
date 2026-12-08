# Proposal: HU-02.22 Editar acudiente

Historia: [docs/backlog/epic-02-players-guardians/hu-02-22-edit-guardian.md](../../../docs/backlog/epic-02-players-guardians/hu-02-22-edit-guardian.md)

## Why

La ficha del acudiente solo se puede consultar: un celular o un correo equivocado no se puede corregir desde la app, aunque la API ya lo permite (HU-02.10).

## What Changes

- Móvil: «Editar» en la ficha del acudiente (OWNER y ADMIN) y la pantalla «Editar a <nombre>».
- API: `GET /guardians/{guardianId}` agrega `firstName` y `lastName`.
- Sin rutas, tablas, políticas ni migración nuevas.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `players`: la ficha del acudiente trae nombres y apellidos por separado.
- `mobile-players`: editar al acudiente.

## Impact

- `People/Features/GetGuardian`, `openapi/v1.json`, `packages/api-client`.
- `features/players`: `edit-guardian-screen`, `guardian-screen` y la ruta `guardians/[guardianId]/edit`.
- **Delicada** (datos personales y permisos): revisión del Product Owner en el PR.
