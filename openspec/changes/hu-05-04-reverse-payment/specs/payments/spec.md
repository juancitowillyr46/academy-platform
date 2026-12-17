## Purpose

Registrar los pagos tal como llegan, repartidos entre cobros, consultarlos, revertirlos y entregar un recibo de caja (EP-05).

## ADDED Requirements

### Requirement: Reversing a payment restores its charges
Revertir un pago CONFIRMED con un motivo SHALL dejarlo REVERSED con fecha, quién lo revirtió y el motivo, y SHALL devolver a sus cobros el saldo y el estado (PENDING o PARTIAL).

#### Scenario: [Int] Revertir
- **WHEN** ADMIN revierte un pago que dejó un cobro PAID y otro PARTIAL, y el segundo tenía otro abono anterior
- **THEN** 200 con `reversal`; el primero vuelve a PENDING y el segundo a PARTIAL con el saldo correcto

### Requirement: A reversed payment keeps its receipt number
Un pago revertido SHALL conservar su número de recibo, y el siguiente pago SHALL recibir un número nuevo.

#### Scenario: [Int] Número conservado
- **WHEN** se revierte el pago con recibo «RC-000005» y se registra otro
- **THEN** el revertido sigue con «RC-000005» y el nuevo recibe «RC-000006»

### Requirement: A payment is reversed once and with a reason
Un pago ya REVERSED SHALL responder 409 `PAYMENT_ALREADY_REVERSED`; un motivo vacío, 400 `VALIDATION_ERROR`.

#### Scenario: [Int] Dos veces o sin motivo
- **WHEN** se revierte dos veces el mismo pago, también a la vez, y otro sin motivo
- **THEN** solo una reversa pasa, la otra recibe 409; sin motivo, 400; nada más cambia

### Requirement: A reversal and a payment at the same time keep the balance right
Una reversa y un pago a la vez sobre el mismo cobro SHALL dejar el saldo correcto, sin 500.

#### Scenario: [Int] Reversa y pago a la vez
- **WHEN** se revierte un pago de un cobro mientras otro pago abona a ese cobro
- **THEN** el saldo final es el monto menos los abonos confirmados y ninguna responde 500

### Requirement: Only owners and admins reverse
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`; un pago de otra academia, 404.

#### Scenario: [Int] Roles y aislamiento
- **WHEN** STAFF y VIEWER revierten un pago, y ADMIN de A revierte uno de B
- **THEN** reciben 403, 403 y 404, y nada cambia
