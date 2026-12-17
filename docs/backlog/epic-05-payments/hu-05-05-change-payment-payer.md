# HU-05.05 Cambiar el pagador de un pago
Post-MVP · S · Depende de: HU-05.01

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner, quiero corregir quién hizo el pago, para que la factura salga a nombre correcto.

**Criterios de aceptación**
1. `[Int]` Dado un pago sin factura (o con factura REJECTED) y un acudiente vinculado a los jugadores de los cobros, cuando cambio el pagador, entonces se guarda y queda en `audit_logs` (anterior y nuevo).
2. `[Int]` Dada una factura PENDING o ISSUED, entonces responde 409 `PAYMENT_ALREADY_INVOICED` (también lo impide el trigger).
3. `[Int]` Dado un ADMIN o STAFF, entonces responde 403 `INSUFFICIENT_ROLE`.

**Contrato**
- `PATCH /api/v1/tenants/{tenantId}/payments/{paymentId}/payer` → 200
- Petición: `{ payerGuardianId }`
- Errores: 403 `INSUFFICIENT_ROLE` · 409 `PAYER_NOT_LINKED` · 409 `PAYMENT_ALREADY_INVOICED`

**Impacto en arquitectura:** —
**Impacto en documentación:** —
