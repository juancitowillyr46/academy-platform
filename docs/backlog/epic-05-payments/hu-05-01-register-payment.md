# HU-05.01 Registrar pago con abonos a uno o varios cobros
MVP · M · Depende de: EP-04

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

**Descripción:** como admin o staff, quiero registrar un pago y aplicarlo a uno o varios cobros, para que el estado de cuenta quede al día aunque paguen por partes.

**Criterios de aceptación**
1. `[Int]` Dado un cobro de $120.000, cuando aplico $60.000, entonces queda PARTIAL con saldo de $60.000; dado otro cobro cubierto completo, queda PAID → 201.
2. `[Int]` Dado un acudiente principal o secundario vinculado al jugador de cada cobro, entonces puede pagar; si no está vinculado, 409 `PAYER_NOT_LINKED`.
3. `[Int]` Dado un abono mayor al saldo o la suma de abonos mayor al pago, entonces 409 `ALLOCATION_EXCEEDS_BALANCE`; dado un cobro PAID o VOID, 409 `CHARGE_ALREADY_PAID`.
4. `[Int]` Dado el mismo `Idempotency-Key` dos veces, entonces se crea un solo pago y la segunda respuesta es igual a la primera.
5. `[Unit]` Dado el reparto de un pago, entonces el estado de cada cobro se calcula bien (PENDING, PARTIAL, PAID).
6. `[Int]` Dado un acudiente con pagos, entonces no se puede borrar: 409 `GUARDIAN_IN_USE` (HU-02.11).

**Contrato**
- `POST /api/v1/tenants/{tenantId}/payments` → 201 · encabezado obligatorio `Idempotency-Key`
- Petición: `{ payerGuardianId, amount, method, reference, paidAt, notes, allocations: [{ chargeId, amount }] }`
- Respuesta: `{ id, amount, method, status, allocations: [{ chargeId, amount, chargeStatus, chargeBalance }], invoiceStatus }`
- `GET /api/v1/tenants/{tenantId}/payments/{paymentId}` → 200
- Errores: 400 `VALIDATION_ERROR` · 409 `PAYER_NOT_LINKED` · 409 `ALLOCATION_EXCEEDS_BALANCE` · 409 `CHARGE_ALREADY_PAID`

**Notas técnicas:** tablas `payments`, `payment_allocations`, `charges`; todo en una transacción. El comprobante (foto) se sube en una segunda llamada cuando exista `IFileStorage` en el móvil. Si quien entrega el dinero no es el pagador, va en `notes`.
**Impacto en arquitectura:** primer uso de `Idempotency-Key` (tabla o caché de llaves).
**Impacto en documentación:** —
