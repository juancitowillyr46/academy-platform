# HU-05.01 Registrar pago con abonos a uno o varios cobros
MVP · M · Depende de: HU-04.03, HU-04.09

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/payments, openspec/specs/database-rls, openspec/specs/players

Cambio: openspec/changes/hu-05-01-whole-pesos

**Descripción:** como owner, admin o staff, quiero registrar un pago y aplicarlo a uno o varios cobros, también de hermanos, para que la cuenta quede al día aunque paguen por partes.

**Criterios de aceptación**
1. `[Int]` Dado un cobro de $120.000, cuando aplico $60.000, entonces queda PARTIAL con saldo de $60.000; dado otro cobro cubierto completo, queda PAID → 201. Un mismo pago puede cubrir cobros de varios jugadores.
2. `[Int]` Dado un acudiente principal o secundario vinculado al jugador de cada cobro, entonces puede pagar; si no está vinculado a alguno, 409 `PAYER_NOT_LINKED` y nada cambia.
3. `[Int]` Dado un abono mayor al saldo de su cobro, entonces 409 `ALLOCATION_EXCEEDS_BALANCE`; dado un cobro PAID o VOID, 409 `CHARGE_ALREADY_PAID`. Dados abonos que no suman el valor del pago, 400 `VALIDATION_ERROR`: no hay saldo a favor.
4. `[Int]` Dado el mismo `Idempotency-Key` dos veces con la misma petición, entonces se crea un solo pago y la segunda respuesta es igual a la primera; con otra petición, 409 `IDEMPOTENCY_KEY_REUSED`. Sin el encabezado, 400 `VALIDATION_ERROR`.
5. `[Unit]` Dado el reparto de un pago, entonces el estado de cada cobro se calcula bien (PENDING, PARTIAL, PAID).
6. `[Int]` Dados dos pagos al mismo tiempo sobre el mismo cobro, entonces solo pasa el que cabe en el saldo; el otro responde 409 `ALLOCATION_EXCEEDS_BALANCE`, nunca 500.
7. `[Int]` Dado un pago registrado, entonces recibe el siguiente número de recibo de la academia, sin saltos ni repetidos aunque se registren a la vez (único `(tenant_id, receipt_number)`); cada academia empieza en 1. Se muestra con el prefijo fijo «RC» y 6 dígitos: «RC-000124» (`receiptCode`).
8. `[Int]` Dado un pago registrado, entonces guarda lo que mostrará el recibo aunque después cambie: el saldo de cada cobro después del abono, el total que queda pendiente del acudiente responsable y el nombre de quien lo registró.
9. `[Int]` Dado un STAFF, entonces puede registrar el pago aunque cambie el estado de los cobros; la base sigue sin dejarle anular un cobro (VOID). VIEWER recibe 403 `INSUFFICIENT_ROLE`.
10. `[Int]` Dado un acudiente con pagos, entonces no se puede borrar: 409 `GUARDIAN_IN_USE` (HU-02.11).
11. `[Int]` Dado un pago o un cobro de otra academia, entonces 404 y nada cambia.
12. `[Int]` Dado un pago o un abono con centavos, entonces 400 `VALIDATION_ERROR` y no se guarda nada: los valores van en pesos enteros, como los precios (HU-04.01).

**Contrato**
- `POST /api/v1/tenants/{tenantId}/payments` → 201 · encabezado obligatorio `Idempotency-Key`
- Petición: `{ payerGuardianId, amount, method, reference, paidOn, notes, allocations: [{ chargeId, amount }] }`; `method`: CASH, TRANSFER, NEQUI, DAVIPLATA, CARD; `paidOn` es la fecha elegida (no futura).
- Respuesta: `{ id, receiptCode, amount, method, reference, paidOn, registeredAt, status, payer: { id, fullName }, registeredByName, pendingAfter, allocations: [{ chargeId, description, playerName, amount, balanceAfter }] }`
- `GET /api/v1/tenants/{tenantId}/payments/{paymentId}` → 200, la misma respuesta más `reversal: { reversedAt, reversedByName, reason }` si se revirtió (HU-05.04).
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND` · 409 `PAYER_NOT_LINKED` · 409 `ALLOCATION_EXCEEDS_BALANCE` · 409 `CHARGE_ALREADY_PAID` · 409 `IDEMPOTENCY_KEY_REUSED`

**Notas técnicas:** tablas nuevas `payments`, `payment_allocations` y `receipt_counters` (una fila por academia; el número se toma en la misma transacción, por eso no hay saltos); todo en una transacción serializable con reintento. La llave va en `payments` (`idempotency_key`, `request_hash`, único por academia). La deuda es del acudiente responsable de cada cobro (`responsible_guardian_id`): `pendingAfter` suma sus cobros. El celular propone el reparto de la deuda más vieja a la más nueva; la API solo valida. Si quien entrega el dinero no es el pagador, va en `notes`. Sin foto del comprobante por ahora. Política nueva: STAFF puede modificar `charges`, y `guard_charge` le impide el VOID. `GUARDIAN_IN_USE` usa `PayersAmong` en `IPlayerCharges`.
**Impacto en arquitectura:** primer uso de `Idempotency-Key` (columna de `payments`).
**Impacto en documentación:** [5.4](../../data-model.md#54-diccionario-de-datos) (`payments` con `paid_on`, número de recibo, llave y datos guardados para el recibo; `payment_allocations.balance_after`; `receipt_counters`; RLS de `charges` para STAFF), [5.5](../../data-model.md#55-reglas-de-integridad-clave) (número de recibo sin saltos, sin saldo a favor), [6.2](../../conventions.md#62-api-rest) (`IDEMPOTENCY_KEY_REUSED`), [open-questions.md](../../open-questions.md) (se cierra «Distribución automática de pagos»: de la deuda más vieja a la más nueva).
