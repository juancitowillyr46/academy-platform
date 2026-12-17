Historia: [docs/backlog/epic-05-payments/hu-05-09-charges-screens.md](../../../docs/backlog/epic-05-payments/hu-05-09-charges-screens.md)

# Proposal: HU-05.09 Pantallas de cobros, movimientos y estado de cuenta

## Why

Saber desde el celular quién debe y qué se pagó, para cobrar (bocetos 5, 6, 6b, 10, 14 y 14b).

## What Changes

- Pestaña nueva «Cobros» (entre «Buscar» y «Academia»): vencido y recibido hoy, «Vencidos» por acudiente y «Pagos de hoy».
- Ficha del jugador: pendiente por pagar, «Ver movimientos» y «Registrar pago».
- Movimientos del jugador: cobros y pagos.
- Ficha del acudiente: «Lo que debe», cobros pendientes y últimos pagos.
- VIEWER no ve nada de esto.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `mobile-billing`: pantallas de cobros y pagos.

## Impact

- `apps/mobile`: `features/billing` (consultas y pantallas), ruta de la pestaña y de movimientos; la sección de la ficha del jugador y del acudiente la monta la ruta.
- `packages/api-client` ya regenerado por HU-05.02 y HU-05.03. Sin cambios en la API.
