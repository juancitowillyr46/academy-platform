Historia: [docs/backlog/epic-05-payments/hu-05-01-register-payment.md](../../../docs/backlog/epic-05-payments/hu-05-01-register-payment.md)

# Proposal: HU-05.01 Registrar pago con abonos a uno o varios cobros

## Why

La academia recibe pagos por partes y a veces uno solo cubre a varios hermanos. Hoy los cobros existen, pero no hay forma de registrar lo que se pagó ni de numerar el recibo.

## What Changes

- `POST /payments` con `Idempotency-Key`: un pago con sus abonos, en una transacción serializable; los cobros pasan a PARTIAL o PAID.
- `GET /payments/{paymentId}`: el pago con sus abonos.
- Número de recibo consecutivo por academia, sin saltos, y datos guardados para el recibo (saldo después de cada abono, total pendiente, nombre de quien registró).
- Sin saldo a favor: los abonos suman exactamente el pago.
- STAFF puede cambiar el estado de los cobros, pero la base le sigue impidiendo anularlos.
- Un acudiente con pagos no se puede borrar (`GUARDIAN_IN_USE`).

## Capabilities

### New Capabilities
- `payments`: registrar, consultar y revertir pagos, y el recibo de caja.

### Modified Capabilities
- `database-rls`: RLS de `payments`, `payment_allocations` y `receipt_counters`; STAFF modifica `charges` sin poder anularlos.
- `players`: un acudiente que pagó no se borra.

## Impact

- Módulo `Billing`: slices `RegisterPayment` y `GetPayment`; entidades `Payment`, `PaymentAllocation`, `ReceiptCounter`; regla de estado del cobro en `Domain`.
- `Billing.Contracts.IPlayerCharges.PayersAmongAsync`; `People.Contracts` (acudiente vinculado y nombres por lote); `Tenancy.Contracts` (nombre del perfil propio).
- Migración `AddPayments`: tres tablas, políticas, trigger `guard_payment`, cambio de `charges_update` y de `guard_charge`.
- `openapi/v1.json` y `packages/api-client` regenerados.
- Docs: 5.4, 5.5, 6.2 (`IDEMPOTENCY_KEY_REUSED`), open-questions.md.
- **Delicada** (dinero, permisos y aislamiento): revisión del Product Owner en el PR.
