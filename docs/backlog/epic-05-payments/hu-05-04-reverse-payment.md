# HU-05.04 Revertir un pago
MVP · S · Depende de: HU-05.01

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner o admin, quiero revertir un pago mal registrado, para que los cobros recuperen su saldo.

**Criterios de aceptación**
1. `[Int]` Dado un pago CONFIRMED y un motivo, cuando lo revierto, entonces queda REVERSED y sus cobros recuperan el saldo.
2. `[Int]` Dado un pago con factura ISSUED, entonces responde 409 `PAYMENT_ALREADY_INVOICED` (requeriría nota crédito).
3. `[Int]` Dado un STAFF, entonces responde 403 `INSUFFICIENT_ROLE`.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/payments/{paymentId}/reverse` → 200
- Petición: `{ reason }`
- Errores: 403 `INSUFFICIENT_ROLE` · 409 `PAYMENT_ALREADY_INVOICED`

**Impacto en arquitectura:** —
**Impacto en documentación:** —
