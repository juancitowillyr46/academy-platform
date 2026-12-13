Historia: [docs/backlog/epic-04-concepts-enrollments/hu-04-10-enrollment-screens.md](../../../docs/backlog/epic-04-concepts-enrollments/hu-04-10-enrollment-screens.md)


# Proposal: HU-04.10 Pantallas de la inscripción en la ficha y filtro «Sin cobros»

## Why

Desde el celular hay que ver cómo quedó inscrito un jugador, asignar o quitar sus cobros y encontrar a quienes no los tienen.

## What Changes

- Ficha: sección «Inscripción», «Asignar cobros» y «Quitar cobros».
- Buscar: filtro «Sin cobros»; `GET /players` acepta `withoutCharges=true`.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `mobile-players`: ficha y búsqueda.
- `players`: filtro por cobros.

## Impact

- `apps/mobile` (`features/players`, `features/billing`); `People.SearchPlayers` y `Billing.Contracts`.
- `openapi/v1.json` y `packages/api-client` regenerados. Sin migración.
- **Delicada** (dinero y permisos): revisión del Product Owner en el PR.
