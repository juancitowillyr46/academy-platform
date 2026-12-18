Historia: [docs/backlog/epic-05-payments/hu-05-03-guardian-account-statement.md](../../../docs/backlog/epic-05-payments/hu-05-03-guardian-account-statement.md)

# Proposal: HU-05.03 Estado de cuenta del acudiente

## Why

En la ficha del acudiente hay que ver cuánto debe y de qué, por jugador, para cobrarle o registrar su pago (boceto 10).

## What Changes

- `GET /guardians/{guardianId}/account-statement`: totales, cobros pendientes por jugador y los últimos 5 pagos.
- `v_account_statements` deja de existir en 5.7: es una consulta sobre `v_charge_balances` y `payments`.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `payments`: estado de cuenta del acudiente.

## Impact

- Módulo `Billing`: slice `GetAccountStatement`. Sin migración.
- `openapi/v1.json` y `packages/api-client` regenerados.
- Docs: 5.7, open-questions.md (se cierra «Estado de cuenta»).
- **Delicada** (dinero y aislamiento): revisión del Product Owner en el PR.
