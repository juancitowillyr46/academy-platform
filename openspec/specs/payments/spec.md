# payments Specification

## Purpose

Registrar los pagos tal como llegan, repartidos entre cobros, revertirlos y entregar un recibo de caja (EP-05).

## Requirements

### Requirement: A payment is allocated to one or more charges
Registrar un pago SHALL aplicar cada abono a su cobro y dejarlo PARTIAL si queda saldo o PAID si queda en 0; un mismo pago SHALL poder cubrir cobros de varios jugadores.

#### Scenario: [Int] Abono parcial y cobro completo
- **WHEN** STAFF registra un pago de $160.000 con $60.000 a un cobro de $120.000 y $100.000 a un cobro de $100.000 de un hermano
- **THEN** 201, el primero queda PARTIAL con saldo $60.000 y el segundo PAID

### Requirement: Only a linked guardian pays
El pagador SHALL estar vinculado (principal o secundario) al jugador de cada cobro; si no, SHALL responder 409 `PAYER_NOT_LINKED`.

#### Scenario: [Int] Pagador no vinculado
- **WHEN** paga un acudiente vinculado al jugador de un cobro pero no al de otro
- **THEN** 409 `PAYER_NOT_LINKED` y no se guarda nada

### Requirement: Allocations never exceed the balance and there is no credit
Un abono mayor al saldo SHALL responder 409 `ALLOCATION_EXCEEDS_BALANCE`; un cobro PAID o VOID, 409 `CHARGE_ALREADY_PAID`; abonos que no suman el pago, 400 `VALIDATION_ERROR`.

#### Scenario: [Int] Reglas del reparto
- **WHEN** se abona más que el saldo, se abona a un cobro PAID o VOID, o los abonos suman distinto del pago
- **THEN** responden 409 `ALLOCATION_EXCEEDS_BALANCE`, 409 `CHARGE_ALREADY_PAID` y 400 `VALIDATION_ERROR`, y nada cambia

### Requirement: The same Idempotency-Key creates one payment
Con la misma `Idempotency-Key` y la misma petición SHALL devolver el mismo pago sin crear otro; con otra petición, 409 `IDEMPOTENCY_KEY_REUSED`; sin el encabezado, 400 `VALIDATION_ERROR`.

#### Scenario: [Int] Reintento del celular
- **WHEN** se envía dos veces la misma petición con la misma llave, también a la vez, y después otra petición con esa llave
- **THEN** hay un solo pago, las dos primeras respuestas son 201 e iguales, y la tercera es 409 `IDEMPOTENCY_KEY_REUSED`

### Requirement: Charge status follows its allocations
El estado del cobro SHALL ser PENDING sin abonos, PARTIAL con abonos menores al monto y PAID cuando suman el monto.

#### Scenario: [Unit] Estado del cobro
- **WHEN** se calcula el estado con abonos de 0, una parte y el total
- **THEN** da PENDING, PARTIAL y PAID

### Requirement: Concurrent payments never overpay a charge
Dos pagos a la vez sobre el mismo cobro SHALL dejar pasar solo lo que cabe en el saldo; el otro SHALL responder 409 `ALLOCATION_EXCEEDS_BALANCE`, nunca 500.

#### Scenario: [Int] Pagos a la vez
- **WHEN** dos pagos de $50.000 llegan a la vez a un cobro con saldo $80.000
- **THEN** uno responde 201, el otro 409 `ALLOCATION_EXCEEDS_BALANCE`, y el cobro queda PARTIAL con un solo abono

### Requirement: Receipt numbers are consecutive per academy
Cada pago SHALL recibir el siguiente número de recibo de su academia, desde 1, sin saltos ni repetidos, y SHALL mostrarse como `receiptCode` con el prefijo fijo «RC» y 6 dígitos («RC-000001»).

#### Scenario: [Int] Números a la vez
- **WHEN** se registran 10 pagos a la vez en la academia A y uno en la academia B
- **THEN** A tiene los números 1 a 10 sin repetir y B tiene el 1, que se muestra «RC-000001»

### Requirement: The payment keeps what the receipt shows
El pago SHALL guardar el saldo de cada cobro después del abono, el total pendiente del acudiente responsable y el nombre de quien lo registró, sin cambiar después.

#### Scenario: [Int] Datos guardados
- **WHEN** se registra un pago y después se registra otro sobre los mismos cobros
- **THEN** `GET /payments/{id}` del primero sigue mostrando sus saldos, `pendingAfter` y `registeredByName` originales

### Requirement: Staff registers payments and viewers do not
OWNER, ADMIN y STAFF SHALL poder registrar y consultar pagos; VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`.

#### Scenario: [Int] Roles
- **WHEN** STAFF registra un pago y VIEWER intenta registrar y consultar uno
- **THEN** STAFF recibe 201 y VIEWER 403 en las dos

### Requirement: Payments are isolated between academies
Un pago, un cobro o un acudiente de otra academia SHALL responder 404 y nada cambia.

#### Scenario: [Int] Aislamiento
- **WHEN** un miembro de A registra un pago con un cobro o un pagador de B, o consulta un pago de B
- **THEN** responde 404 y B no cambia
