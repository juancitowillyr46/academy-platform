# Design: HU-05.01

## Context

Los cobros (`charges`) existen desde HU-04.03 y solo OWNER y ADMIN los modifican; `guard_charge` solo deja cambiar `status` y `void_reason`. No existen `payments` ni `payment_allocations`. Billing ve a People solo por `People.Contracts` y a Tenancy por `Tenancy.Contracts`.

## Contrato

`POST /api/v1/tenants/{tenantId}/payments` (OWNER, ADMIN, STAFF) · encabezado obligatorio `Idempotency-Key` (texto de 1 a 100 caracteres).

Petición:
```json
{ "payerGuardianId": "…", "amount": 100000, "method": "NEQUI", "reference": "M98765432", "paidOn": "2026-12-05", "notes": null,
  "allocations": [{ "chargeId": "…", "amount": 40000 }, { "chargeId": "…", "amount": 60000 }] }
```
- `amount` > 0 con 2 decimales; `method` en CASH, TRANSFER, NEQUI, DAVIPLATA, CARD; `reference` ≤ 100; `notes` ≤ 500; `paidOn` no posterior a hoy en la zona horaria de la academia.
- `allocations`: al menos uno, sin cobros repetidos, cada `amount` > 0, y la suma igual a `amount`.

Respuesta 201 (y 200 en `GET /payments/{paymentId}`):
```json
{ "id": "…", "receiptCode": "RC-000124", "amount": 100000, "method": "NEQUI", "reference": "M98765432", "paidOn": "2026-12-05",
  "registeredAt": "2026-12-05T19:10:00-05:00", "status": "CONFIRMED", "payer": { "id": "…", "fullName": "Laura Ríos" },
  "registeredByName": "Diego Pérez", "pendingAfter": 180000,
  "allocations": [{ "chargeId": "…", "description": "Uniforme completo", "playerName": "Tomás Ríos", "amount": 40000, "balanceAfter": 0 }],
  "reversal": null }
```

Errores: 400 `VALIDATION_ERROR` · 401 · 403 `INSUFFICIENT_ROLE` / `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` (pago, cobro o pagador de otra academia o inexistente) · 409 `PAYER_NOT_LINKED` · 409 `ALLOCATION_EXCEEDS_BALANCE` · 409 `CHARGE_ALREADY_PAID` · 409 `IDEMPOTENCY_KEY_REUSED`.

## Tablas (migración `AddPayments`)

- **`payments`**: `payer_guardian_id` (FK compuesta → guardians), `amount numeric(12,2) > 0`, `method`, `reference`, `paid_on date`, `notes`, `status` (CONFIRMED, REVERSED), `receipt_number integer` (único `(tenant_id, receipt_number)`), `registered_by_member_id` (FK compuesta → tenant_members), `registered_by_name text`, `pending_after numeric(12,2)`, `idempotency_key text` y `request_hash text` (único `(tenant_id, idempotency_key)`), columnas de auditoría. Las de la reversa las agrega HU-05.04. Índices `(tenant_id, payer_guardian_id)` y `(tenant_id, paid_on)`.
- **`payment_allocations`**: `payment_id`, `charge_id` (FK compuestas), `amount > 0`, `balance_after numeric(12,2) >= 0`; único `(payment_id, charge_id)`; índice `(tenant_id, charge_id)`.
- **`receipt_counters`**: `tenant_id` PK, `last_number integer`.
- `receipt_path` de 5.4 no se crea: sin foto del comprobante.
- **RLS:** select e insert para OWNER, ADMIN y STAFF en las tres; update de `payments` solo OWNER y ADMIN (para HU-05.04); update de `receipt_counters` para OWNER, ADMIN y STAFF; sin delete. `payment_allocations` sin update.
- **Trigger `guard_payment`:** un pago solo puede pasar de CONFIRMED a REVERSED (las columnas las fija HU-05.04); todo lo demás es histórico. `payment_allocations` sin grant de update.
- **`charges`:** `charges_update` agrega STAFF; `guard_charge` rechaza que alguien sin OWNER o ADMIN deje un cobro en VOID (`has_role`).

## Decisions

- **Transacción serializable con reintento** (`SerializableTransaction`, ya usada en Billing): lee los cobros y sus abonos confirmados, valida, inserta y actualiza estados. Dos pagos sobre el mismo cobro chocan (40001), el segundo reintenta, lee el saldo nuevo y responde 409. Se eligió frente a `SELECT … FOR UPDATE` porque ya es el patrón del módulo y cubre también la llave y el contador. El índice `(tenant_id, charge_id)` evita que el predicado bloquee toda la tabla.
- **Número de recibo:** `insert into receipt_counters … on conflict (tenant_id) do update set last_number = last_number + 1 returning last_number`, dentro de la misma transacción. Si la transacción falla, el número no se consume: sin saltos. Los pagos de una academia se serializan en esa fila; es aceptable para el volumen de una academia. Una secuencia de Postgres deja saltos y no es por academia.
- **Prefijo «RC» (decisión del 2026-12-17):** la base guarda solo el entero; la API arma `receiptCode` («RC-» y 6 dígitos, más si pasa de 999.999) en un solo lugar de Billing, que usan la respuesta, la lista y el PDF. El celular nunca lo arma. Sin prefijo por academia ni reinicio por año.
- **Llave de idempotencia en `payments`:** se guarda con el hash SHA-256 de la petición normalizada. Antes de validar se busca la llave: misma llave y mismo hash → se devuelve el pago guardado (201, mismo cuerpo); hash distinto → 409. Dos peticiones a la vez con la misma llave: la segunda choca con el único (23505), reintenta y encuentra la primera. No se usa caché ni tabla aparte: el pago y su llave se guardan juntos o no se guardan.
- **Saldo:** monto del cobro menos la suma de sus abonos de pagos CONFIRMED. La regla del estado vive en `Domain` (`ChargeBalance`), con su prueba unitaria; `Charge.HasPayments` pasa a mirar los abonos confirmados (lo pedía el comentario de `RemoveCharges`).
- **`pendingAfter`:** suma de los saldos, después del pago, de los cobros no anulados cuyo responsable es alguno de los responsables de los cobros pagados. La deuda es del responsable, no del pagador.
- **`registeredByName`:** el `full_name` del perfil propio (la política de `profiles` deja leer el propio), por un método nuevo en `Tenancy.Contracts`. No se usa `tenant_member_identities`, que solo ven OWNER y ADMIN.
- **Pagador vinculado y nombres:** `People.Contracts` agrega una consulta de los jugadores vinculados a un acudiente y otra de nombres de jugadores y acudientes por lote; cada una es una sola consulta.
- **`GUARDIAN_IN_USE`:** `IPlayerCharges.PayersAmongAsync(guardianIds)`, usado por el borrado de acudientes junto a `ResponsibleAmongAsync`.
- **Validación:** la forma con FluentValidation (incluida la suma y la llave); las reglas con `Result` (6.1).

## Ajustes al implementar

- **Reintentos:** con 10 pagos a la vez, 5 intentos no alcanzaban (40001 en la fila del contador). Registrar un pago usa hasta 12 intentos, con una espera corta al azar entre ellos (`SerializableTransaction`).
- **Llave:** el encabezado se valida en el handler (`IdempotencyKey.Check`), no en FluentValidation, que solo ve el cuerpo; el error va en el campo `idempotencyKey`. `paidOn` no futuro también va en el handler: necesita la zona horaria de la academia.
- **`Charge.HasPayments`** sigue mirando el estado: ahora solo un pago deja un cobro PARTIAL o PAID (un cobro gratis nace PAID y no cuenta).
- **Escenario de concurrencia:** dos pagos de $50.000 sobre un saldo de $80.000. Con dos de $80.000 el perdedor encuentra el cobro PAID y el criterio 3 manda `CHARGE_ALREADY_PAID`.
- **`registered_by_name`** admite nulo: un miembro puede no tener perfil.
- **Orden de los abonos** en la respuesta: por vencimiento y descripción del cobro.
- **`tenant_members`** recibe la llave `(tenant_id, id)` para la FK compuesta de `payments`. `app_api.sql` vuelve a quitar UPDATE en `payment_allocations`, porque da UPDATE a todas las tablas.
- **Borrar un jugador** tampoco borra a un acudiente huérfano que hizo pagos.

## Risks / Trade-offs

- [El contador serializa los pagos de una academia] → Volumen bajo; la prueba de 10 pagos a la vez lo cubre.
- [Más reintentos con mucho uso a la vez] → 12 intentos con espera al azar; la prueba de concurrencia exige 201 o 409, nunca 500.
- [Cambiar `charges_update` amplía permisos de STAFF] → `guard_charge` impide VOID y cualquier otra columna; prueba en la base.

## Migration Plan

Migración nueva, sin datos que mover. Reversa: borrar las tres tablas y devolver `charges_update` y `guard_charge` a la versión de HU-04.03.
