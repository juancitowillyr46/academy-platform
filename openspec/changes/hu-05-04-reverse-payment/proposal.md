Historia: [docs/backlog/epic-05-payments/hu-05-04-reverse-payment.md](../../../docs/backlog/epic-05-payments/hu-05-04-reverse-payment.md)

# Proposal: HU-05.04 Revertir un pago

## Why

Un pago mal registrado no se borra: se revierte, sus cobros recuperan el saldo y el recibo queda anulado.

## What Changes

- `POST /payments/{paymentId}/reverse` con motivo (OWNER y ADMIN): el pago queda REVERSED con fecha, quién y motivo; los cobros vuelven a PENDING o PARTIAL.
- El número de recibo se conserva y no se reutiliza.
- Error nuevo `PAYMENT_ALREADY_REVERSED`.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `payments`: revertir un pago.
- `database-rls`: solo OWNER y ADMIN revierten, también en la base.

## Impact

- Módulo `Billing`: slice `ReversePayment`; `GetPayment` devuelve `reversal`.
- Migración `AddPaymentReversal`: columnas `reversed_at`, `reversed_by_member_id`, `reversed_by_name`, `reversal_reason`; `guard_payment` las exige al pasar a REVERSED.
- `openapi/v1.json` y `packages/api-client` regenerados.
- Docs: 5.4, 6.2 (`PAYMENT_ALREADY_REVERSED`).
- **Delicada** (dinero y permisos): revisión del Product Owner en el PR.
