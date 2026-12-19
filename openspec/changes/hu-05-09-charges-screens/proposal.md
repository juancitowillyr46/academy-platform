Historia: [docs/backlog/epic-05-payments/hu-05-09-charges-screens.md](../../../docs/backlog/epic-05-payments/hu-05-09-charges-screens.md)

# Proposal: HU-05.09 Pantallas de cobros, movimientos y estado de cuenta

## Why

Saber desde el celular quién debe y qué se pagó, para cobrar (bocetos 5, 6, 6b, 10, 14 y 14b).

## What Changes

- Pestaña nueva «Cobros» (entre «Buscar» y «Academia»): vencido y recibido hoy, «Vencidos» por acudiente y «Pagos de hoy».
- Ficha del jugador: pendiente por pagar y «Ver movimientos», también si está inactivo y debe.
- Movimientos del jugador: cobros y pagos.
- Ficha del acudiente: «Lo que debe» y dos pestañas: pendientes y últimos pagos.
- VIEWER no ve nada de esto.
- API: `today` en el resumen de cobros, `newestFirst` y `responsibleGuardianId` en la lista de cobros.
- «Registrar pago» y abrir un pago quedan para HU-05.10: sus pantallas no existen todavía.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `mobile-billing`: pantallas de cobros y pagos.
- `payments`: los tres agregados a las consultas de cobros.

## Impact

- `apps/mobile`: `features/billing` (consultas y pantallas), ruta de la pestaña y de movimientos; la sección de la ficha del jugador y del acudiente la monta la ruta.
- `packages/domain`: quién maneja dinero y el valor abreviado.
- `apps/api`: `GetChargesSummary` y `ListCharges`; `v1.json` y `packages/api-client` regenerados. Sin migración ni cambios de permisos.
