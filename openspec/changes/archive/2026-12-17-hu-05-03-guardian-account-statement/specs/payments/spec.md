## Purpose

Registrar los pagos tal como llegan, repartidos entre cobros, consultarlos, revertirlos y entregar un recibo de caja (EP-05).

## ADDED Requirements

### Requirement: The account statement groups pending charges by player
El estado de cuenta SHALL incluir los cobros pendientes de los que el acudiente es responsable, agrupados por jugador, con monto, abonado, saldo, vencimiento y si está vencido.

#### Scenario: [Int] Dos jugadores
- **WHEN** se pide el estado de cuenta de un acudiente responsable de cobros de dos jugadores
- **THEN** trae los dos jugadores con sus cobros pendientes y los saldos correctos

### Requirement: The account statement has totals and recent payments
El estado de cuenta SHALL incluir el total adeudado, el total vencido y los últimos 5 pagos que hizo el acudiente, con fecha, medio, conceptos, valor y estado.

#### Scenario: [Int] Totales y pagos
- **WHEN** el acudiente debe $280.000, de los que $120.000 están vencidos, y hizo 6 pagos
- **THEN** los totales son $280.000 y $120.000 y vienen los 5 pagos más recientes

### Requirement: A guardian without debt gets an empty statement
Un acudiente sin cobros pendientes SHALL recibir 200 con totales en 0 y sin jugadores.

#### Scenario: [Int] Sin deuda
- **WHEN** se pide el estado de cuenta de un acudiente sin cobros
- **THEN** 200 con totales en 0 y la lista vacía

### Requirement: The account statement is protected
VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`; un acudiente de otra academia o borrado, 404.

#### Scenario: [Int] Roles y aislamiento
- **WHEN** VIEWER pide un estado de cuenta, y ADMIN de A pide el de un acudiente de B y el de uno borrado
- **THEN** VIEWER recibe 403 y ADMIN 404 en los dos
