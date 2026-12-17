# HU-05.04 Revertir un pago
MVP · S · Depende de: HU-05.01

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-05-04-reverse-payment

**Descripción:** como owner o admin, quiero revertir un pago mal registrado, para que los cobros recuperen su saldo y el recibo quede anulado.

**Criterios de aceptación**
1. `[Int]` Dado un pago CONFIRMED y un motivo, cuando lo revierto, entonces queda REVERSED con fecha, quién lo revirtió y el motivo, y sus cobros recuperan el saldo y su estado (PENDING o PARTIAL) → 200.
2. `[Int]` Dado un pago revertido, entonces conserva su número de recibo, que queda anulado; el número no se reutiliza.
3. `[Int]` Dado un pago ya REVERSED, entonces responde 409 `PAYMENT_ALREADY_REVERSED` y nada cambia; dado un motivo vacío, 400 `VALIDATION_ERROR`.
4. `[Int]` Dados un pago y su reversa al mismo tiempo sobre el mismo cobro, entonces el saldo final es correcto y ninguno responde 500.
5. `[Int]` Dado un STAFF o VIEWER, entonces responde 403 `INSUFFICIENT_ROLE` y la base también lo impide; dado un pago de otra academia, 404.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/payments/{paymentId}/reverse` → 200, el pago como en HU-05.01 con `reversal`
- Petición: `{ reason }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND` · 409 `PAYMENT_ALREADY_REVERSED`

**Notas técnicas:** columnas nuevas en `payments`: `reversed_at`, `reversed_by_member_id`, `reversed_by_name` (guardado para el recibo) y `reversal_reason`. Transacción serializable con reintento, igual que registrar. Revertir un pago facturado se resuelve en EP-06 (HU-06.02).
**Impacto en arquitectura:** —
**Impacto en documentación:** [5.4](../../data-model.md#54-diccionario-de-datos) (columnas de la reversa), [6.2](../../conventions.md#62-api-rest) (`PAYMENT_ALREADY_REVERSED`).
