# Design: HU-05.04

## Contrato

`POST /api/v1/tenants/{tenantId}/payments/{paymentId}/reverse` (OWNER, ADMIN) · `{ "reason": "Se registró dos veces." }` (1 a 500 caracteres) → 200 con el pago de HU-05.01 y
`"reversal": { "reversedAt": "2026-12-06T10:00:00-05:00", "reversedByName": "Ana Gómez", "reason": "Se registró dos veces." }`.
Errores: 400 `VALIDATION_ERROR` · 401 · 403 `INSUFFICIENT_ROLE` / `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `PAYMENT_ALREADY_REVERSED`.

## Decisions

- **Misma transacción serializable con reintento que registrar:** lee el pago, sus abonos y los cobros, marca el pago y recalcula el estado de cada cobro con `ChargeBalance` (HU-05.01) sin contar los abonos de este pago. Choca con un pago a la vez sobre el mismo cobro (40001) y el que reintenta lee el estado nuevo.
- **Los abonos no cambian:** el saldo se calcula solo con pagos CONFIRMED (`v_charge_balances`), así que revertir no toca `payment_allocations` ni `receipt_counters`.
- **`reversed_by_name`:** del perfil propio, igual que `registered_by_name`, para que el recibo anulado no cambie (boceto 15f).
- **En la base:** `payments_update` ya es solo OWNER y ADMIN (HU-05.01); `guard_payment` exige fecha, quién y motivo al pasar a REVERSED y rechaza cualquier otro cambio. El nombre puede ir vacío: quien revierte puede no tener perfil, igual que `registered_by_name`.
- **Facturas:** revertir un pago facturado lo resuelve HU-06.02 (`PAYMENT_ALREADY_INVOICED`); hoy no hay facturas.
