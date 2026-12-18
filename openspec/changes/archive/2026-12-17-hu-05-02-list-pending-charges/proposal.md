Historia: [docs/backlog/epic-05-payments/hu-05-02-list-pending-charges.md](../../../docs/backlog/epic-05-payments/hu-05-02-list-pending-charges.md)

# Proposal: HU-05.02 Consultar cobros y pagos

## Why

Para cobrar hay que saber qué debe cada jugador y cada acudiente, quién está vencido y qué se recibió. Las pantallas de cobros (HU-05.09) necesitan estas consultas.

## What Changes

- Vista `v_charge_balances`: abonado y saldo de cada cobro, contando solo pagos CONFIRMED.
- `GET /charges` con filtros por jugador, acudiente responsable, estado y vencido.
- `GET /charges/summary` (vencido de la academia) y `GET /charges/overdue-by-guardian` (quién debe, del que más al que menos).
- `GET /payments` por día, jugador o pagador, y `GET /payments/summary` del día.
- `GET /players/{playerId}`: `balance` con datos reales y conteos; vacío para VIEWER.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `payments`: consultas de cobros y pagos.
- `players`: el saldo de la ficha del jugador.

## Impact

- Módulo `Billing`: slices `ListCharges`, `GetChargesSummary`, `ListOverdueByGuardian`, `ListPayments`, `GetPaymentsSummary`; `IPlayerCharges.BalanceAsync`.
- Módulo `People`: `GetPlayer` llena `balance`; `People.Contracts` da nombres por lote (de HU-05.01).
- Migración `AddChargeBalances`: la vista y el índice `(tenant_id, due_date)` de `charges`.
- `openapi/v1.json` y `packages/api-client` regenerados (cambia `PlayerBalance`).
- Docs: 5.7, nota de HU-02.08.
- **Delicada** (dinero y aislamiento): revisión del Product Owner en el PR.
