Historia: [docs/backlog/epic-02-players-guardians/hu-02-17-enroll-player-screens.md](../../../docs/backlog/epic-02-players-guardians/hu-02-17-enroll-player-screens.md)

# Proposal: HU-02.17 Pantallas de inscribir

## Why

Inscribir en la cancha, con la familia presente.

## What Changes

- "Inscribir" en el inicio (no para VIEWER) y dos pasos: jugador; acudiente y autorización (bocetos 11 a 12e).
- Llama a `POST /players` (HU-02.23) y, si la familia la dio, a `POST /consents`.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `mobile-players`: flujo de inscripción.

## Impact

- Móvil: ruta y pantalla de inscribir, inicio, ficha (aviso). Reutiliza los campos de agregar acudiente y de datos del jugador.
- Sin API ni base de datos nuevas. **Delicada** (datos de menores).
