Historia: [docs/backlog/epic-04-concepts-enrollments/hu-04-11-register-and-enroll.md](../../../docs/backlog/epic-04-concepts-enrollments/hu-04-11-register-and-enroll.md)


# Proposal: HU-04.11 Registrar e inscribir en una sola operación

## Why

Todo jugador debe quedar inscrito. Con dos llamadas, un corte de red deja jugadores sin inscripción.

## What Changes

- `POST /players` inscribe en la misma transacción; `enrollment` es opcional y sin él la inscripción queda sin cobros.
- Migración que inscribe, sin cobros, a los jugadores activos que ya existen.
- «Inscribir» gana el paso 3 «Paquete y cobros».

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `players`: el registro inscribe.
- `enrollments`: jugadores existentes.
- `mobile-players`: paso 3.

## Impact

- `People.RegisterPlayer`, `Billing.Contracts`, `apps/mobile`. Migración de datos `EnrollExistingPlayers`.
- `openapi/v1.json` y `packages/api-client` regenerados. Docs 5.5.
- **Delicada** (datos de menores y dinero): revisión del Product Owner en el PR.
