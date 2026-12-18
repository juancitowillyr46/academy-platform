## Purpose

Registrar los pagos tal como llegan, repartidos entre cobros, consultarlos, revertirlos y entregar un recibo de caja (EP-05).

## ADDED Requirements

### Requirement: Charges are listed with their balance
`GET /charges` SHALL devolver los cobros filtrados por jugador o por acudiente responsable, con monto, abonado, saldo y la fecha en que se terminaron de pagar; sin filtro de estado, solo PENDING y PARTIAL.

#### Scenario: [Int] Cobros de un jugador
- **WHEN** se listan los cobros de un jugador con uno pendiente, uno abonado, uno pagado y uno anulado, sin estado y después con `status=PAID`
- **THEN** la primera trae los dos con saldo y sus montos; la segunda trae el pagado con su fecha de pago

### Requirement: Overdue is computed with the academy date
Un cobro con saldo y vencimiento anterior a hoy en la zona horaria de la academia SHALL venir con `isOverdue = true`.

#### Scenario: [Int] Vencido
- **WHEN** un cobro con saldo vence ayer y otro vence hoy, según la fecha de la academia
- **THEN** el primero viene vencido y el segundo no, y `overdue=true` trae solo el primero

### Requirement: The player file shows its real balance
`GET /players/{playerId}` SHALL dar en `balance` lo pendiente, lo vencido y cuántos cobros hay de cada uno; para VIEWER, `balance` SHALL venir vacío. `GET /charges/summary` SHALL dar lo vencido de la academia y cuántos acudientes lo deben.

#### Scenario: [Int] Saldo de la ficha y de la academia
- **WHEN** ADMIN abre la ficha de un jugador con 3 cobros pendientes, 2 vencidos, y VIEWER abre la misma ficha; y ADMIN pide el resumen
- **THEN** ADMIN ve los totales y los conteos, VIEWER ve `balance` vacío, y el resumen suma lo vencido de todos los acudientes

### Requirement: Overdue guardians are listed by amount
`GET /charges/overdue-by-guardian` SHALL listar a los acudientes responsables con algo vencido, del que más debe al que menos, con sus jugadores, la categoría de cada cobro vencido y el vencimiento más viejo.

#### Scenario: [Int] Vencidos por acudiente
- **WHEN** tres acudientes deben $180.000, $120.000 y $90.000 vencidos, y uno solo debe cobros por vencer
- **THEN** salen los tres en ese orden, con jugadores y categorías, y el cuarto no sale

### Requirement: Payments are listed by day
`GET /payments?paidOn=` SHALL listar los pagos de ese día del más reciente al más antiguo, con los revertidos marcados; `GET /payments/summary` SHALL sumar y contar solo los CONFIRMED.

#### Scenario: [Int] Pagos de hoy
- **WHEN** hoy hay tres pagos y uno revertido
- **THEN** la lista trae los cuatro, el revertido como REVERSED, y el resumen da la suma y el conteo de tres

### Requirement: A player's payments show what was applied to the player
`GET /payments?playerId=` SHALL listar los pagos que tocaron cobros del jugador, con `amount` igual a lo aplicado a ese jugador.

#### Scenario: [Int] Pagos de un jugador
- **WHEN** un pago de $160.000 aplicó $80.000 a cada uno de dos hermanos
- **THEN** en los pagos de cada hermano aparece con $80.000

### Requirement: Charge and payment queries are for members who handle money
Las consultas SHALL responder 403 `INSUFFICIENT_ROLE` a VIEWER y 404 a un jugador o acudiente de otra academia.

#### Scenario: [Int] Roles y aislamiento
- **WHEN** VIEWER pide cobros o pagos, y ADMIN de A filtra por un jugador o acudiente de B
- **THEN** VIEWER recibe 403 y ADMIN 404, sin datos de B
