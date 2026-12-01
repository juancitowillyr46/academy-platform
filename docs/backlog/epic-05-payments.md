# EP-05 — Pagos y estado de cuenta

**Estado:** Pendiente · **Prioridad:** MVP · **Esfuerzo:** 3 S + 2 M

**Descripción**
Registrar los pagos tal como ocurren (parciales, por cualquier acudiente vinculado) y saber quién debe.
- **Incluye:** pago con abonos, cobros pendientes, estado de cuenta, revertir pago, cambiar pagador.
- **No incluye:** cartera por antigüedad y recaudo del mes (Post-MVP), pasarela de pagos.

**Criterios de aceptación**
- El pago de $100.000 de Andrés cubre la mensualidad de enero de Juan (PAID) y abona $40.000 al uniforme (PARTIAL, saldo $80.000).
- El estado de cuenta de María muestra lo de Juan y Sofía con total adeudado y vencido.
- Un pago revertido devuelve el saldo a sus cobros.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| POST | `/api/v1/tenants/{tenantId}/payments` | HU-05.01 |
| GET | `/api/v1/tenants/{tenantId}/payments/{paymentId}` | HU-05.01 |
| GET | `/api/v1/tenants/{tenantId}/charges` | HU-05.02 |
| GET | `/api/v1/tenants/{tenantId}/guardians/{guardianId}/account-statement` | HU-05.03 |
| POST | `/api/v1/tenants/{tenantId}/payments/{paymentId}/reverse` | HU-05.04 |
| PATCH | `/api/v1/tenants/{tenantId}/payments/{paymentId}/payer` | HU-05.05 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| HU-05.01 | Registrar pago con abonos a uno o varios cobros | MVP | M | EP-04 | Pendiente |
| HU-05.02 | Consultar cobros pendientes | MVP | S | HU-05.01 | Pendiente |
| HU-05.03 | Estado de cuenta del acudiente | MVP | M | HU-05.02 | Pendiente |
| HU-05.04 | Revertir un pago | MVP | S | HU-05.01 | Pendiente |
| HU-05.05 | Cambiar el pagador de un pago | MVP | S | HU-05.01 | Pendiente |
| HU-05.06 | Cartera por antigüedad | Post-MVP | S | HU-05.03 | Pendiente |
| HU-05.07 | Recaudo del mes | Post-MVP | S | HU-05.01 | Pendiente |

## HU-05.01 Registrar pago con abonos a uno o varios cobros
MVP · M · Depende de: EP-04 · Pendiente

**Descripción:** como admin o staff, quiero registrar un pago y aplicarlo a uno o varios cobros, para que el estado de cuenta quede al día aunque paguen por partes.

**Criterios de aceptación**
1. `[Int]` Dado un cobro de $120.000, cuando aplico $60.000, entonces queda PARTIAL con saldo de $60.000; dado otro cobro cubierto completo, queda PAID → 201.
2. `[Int]` Dado un acudiente principal o secundario vinculado al jugador de cada cobro, entonces puede pagar; si no está vinculado, 409 `PAYER_NOT_LINKED`.
3. `[Int]` Dado un abono mayor al saldo o la suma de abonos mayor al pago, entonces 409 `ALLOCATION_EXCEEDS_BALANCE`; dado un cobro PAID o VOID, 409 `CHARGE_ALREADY_PAID`.
4. `[Int]` Dado el mismo `Idempotency-Key` dos veces, entonces se crea un solo pago y la segunda respuesta es igual a la primera.
5. `[Unit]` Dado el reparto de un pago, entonces el estado de cada cobro se calcula bien (PENDING, PARTIAL, PAID).

**Contrato**
- `POST /api/v1/tenants/{tenantId}/payments` → 201 · encabezado obligatorio `Idempotency-Key`
- Petición: `{ payerGuardianId, amount, method, reference, paidAt, notes, allocations: [{ chargeId, amount }] }`
- Respuesta: `{ id, amount, method, status, allocations: [{ chargeId, amount, chargeStatus, chargeBalance }], invoiceStatus }`
- `GET /api/v1/tenants/{tenantId}/payments/{paymentId}` → 200
- Errores: 400 `VALIDATION_ERROR` · 409 `PAYER_NOT_LINKED` · 409 `ALLOCATION_EXCEEDS_BALANCE` · 409 `CHARGE_ALREADY_PAID`

**Notas técnicas:** tablas `payments`, `payment_allocations`, `charges`; todo en una transacción. El comprobante (foto) se sube en una segunda llamada cuando exista `IFileStorage` en el móvil. Si quien entrega el dinero no es el pagador, va en `notes`.
**Impacto en arquitectura:** primer uso de `Idempotency-Key` (tabla o caché de llaves).
**Impacto en documentación:** —

## HU-05.02 Consultar cobros pendientes
MVP · S · Depende de: HU-05.01 · Pendiente

**Descripción:** como miembro, quiero ver los cobros pendientes de un jugador o un acudiente, para saber qué cobrar.

**Criterios de aceptación**
1. `[Int]` Dado un filtro por jugador o por acudiente responsable, entonces devuelve sus cobros con monto, abonado y saldo.
2. `[Int]` Dado un cobro con vencimiento pasado y saldo, entonces aparece con `isOverdue = true`.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/charges?playerId=&guardianId=&status=&overdue=&page=` → 200, lista paginada `{ id, description, period, amount, paid, balance, dueDate, status, isOverdue }`
- Errores: 400 `VALIDATION_ERROR`

**Notas técnicas:** vista `v_charge_balances`; vencido calculado con la fecha de la academia.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

## HU-05.03 Estado de cuenta del acudiente
MVP · M · Depende de: HU-05.02 · Pendiente

**Descripción:** como admin o staff, quiero ver el estado de cuenta de un acudiente, para saber cuánto debe y de qué, y compartirlo.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente con dos jugadores, entonces el estado de cuenta incluye los cobros de ambos con monto, abonado y saldo.
2. `[Int]` Entonces incluye total adeudado y total vencido, y los últimos pagos.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/guardians/{guardianId}/account-statement` → 200
- Respuesta: `{ guardian: { id, fullName }, totals: { pending, overdue }, players: [{ playerId, fullName, charges: [...] }], recentPayments: [...] }`
- Errores: 404

**Notas técnicas:** define la vista `v_account_statements` (pendiente en [5.7](../data-model.md#57-vistas)).
**Impacto en arquitectura:** —
**Impacto en documentación:** [5.7](../data-model.md#57-vistas) (definición de `v_account_statements`).

## HU-05.04 Revertir un pago
MVP · S · Depende de: HU-05.01 · Pendiente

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

## HU-05.05 Cambiar el pagador de un pago
MVP · S · Depende de: HU-05.01 · Pendiente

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

## HU-05.06 Cartera por antigüedad
Post-MVP · S · Depende de: HU-05.03 · Pendiente — *por refinar*

**Descripción:** como owner, quiero ver la cartera agrupada por antigüedad (al día, 1–30, 31–60, más de 60 días), para priorizar los cobros.

## HU-05.07 Recaudo del mes
Post-MVP · S · Depende de: HU-05.01 · Pendiente — *por refinar*

**Descripción:** como owner, quiero ver el recaudo por concepto y medio de pago, para conocer los ingresos.
