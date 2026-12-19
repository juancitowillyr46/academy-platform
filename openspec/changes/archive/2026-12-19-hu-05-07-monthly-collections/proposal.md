Historia: [docs/backlog/epic-05-payments/hu-05-07-monthly-collections.md](../../../docs/backlog/epic-05-payments/hu-05-07-monthly-collections.md)

# Proposal: HU-05.07 Recaudo del mes

## Why

Que owner y admin sepan desde el inicio si la academia va bien este mes, sin hacer cuentas (bocetos 3, 3b y 3c).

## What Changes

- API: consulta del recaudo del mes, solo para OWNER y ADMIN: recibido, lo que vence en el mes y cuánto está pagado, lo vencido de antes y el recaudo de 6 meses.
- API: resumen de jugadores activos: cuántos, nuevos del mes, al día y con pagos vencidos. VIEWER recibe vacíos los dos últimos, porque no puede leer cobros.
- Móvil: el inicio muestra esos datos según el rol. Los botones siguen siendo «Inscribir» y «Buscar jugador».

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `payments`: recaudo del mes.
- `players`: resumen de jugadores activos.
- `mobile-players`: contenido del inicio.

## Impact

- `apps/api`: módulos Billing y People, y un método nuevo en `Billing.Contracts`. Lee `payments`, `charges`, `payment_allocations` y `players`; sin migración ni cambios de políticas. `v1.json` y `packages/api-client` regenerados.
- `apps/mobile`: `features/home`. `packages/domain`: quién ve el recaudo.
- `docs/`: `architecture.md` (pantallas del móvil) y `conventions.md` (6.5).
