## ADDED Requirements

### Requirement: The month's collection counts every payment received in it
`GET /payments/monthly-summary` SHALL dar en `received` la suma de los pagos con fecha de pago en el mes en curso, también los de deudas viejas, sin los revertidos.

#### Scenario: [Int] Deuda vieja y pago revertido
- **WHEN** en el mes entran $120.000 para un cobro de este mes, $200.000 para uno del mes pasado y $50.000 que luego se revierten
- **THEN** `received` es $320.000

### Requirement: Progress is measured only on what is due in the month
`due` SHALL sumar el valor de los cobros que vencen en el mes, sin los anulados, y `paid` lo abonado a esos cobros, sin importar la fecha del pago.

#### Scenario: [Int] Solo los cobros del mes
- **WHEN** vencen en el mes un cobro de $100.000 pagado el mes pasado, uno de $80.000 con $30.000 abonados y uno anulado de $70.000, y además se paga una deuda del mes pasado
- **THEN** `due` es $180.000 y `paid` es $130.000

### Requirement: Older debt is shown apart
`overdueBefore` SHALL sumar el saldo de los cobros vencidos antes del primer día del mes, sin incluirlo en `due`.

#### Scenario: [Int] Saldo anterior
- **WHEN** hay un cobro del mes pasado de $90.000 con $40.000 abonados y otro que venció ayer, dentro del mes
- **THEN** `overdueBefore` es $50.000

### Requirement: The last six months are always complete
`months` SHALL traer 6 meses, del más viejo al mes en curso, con lo recibido en cada uno y 0 en los que no tienen pagos; un pago revertido SHALL dejar de sumar en el mes en que se pagó.

#### Scenario: [Int] Meses sin pagos
- **WHEN** hay pagos en el mes en curso, hace 2 meses y hace 6 meses, y uno revertido de hace 1 mes
- **THEN** vienen 6 meses en orden, 4 de ellos en 0, y el de hace 6 meses no aparece

### Requirement: The month is the academy's month
El mes en curso SHALL ser el de hoy en la zona horaria de la academia.

#### Scenario: [Int] Zona horaria
- **WHEN** se pide el recaudo en dos academias cuyas zonas horarias están en fechas distintas
- **THEN** `month` es en cada una el mes de su propia fecha de hoy

### Requirement: Only owners and admins see the month's collection
El recaudo del mes SHALL responder 403 `INSUFFICIENT_ROLE` a STAFF y VIEWER, y 404 a quien no es miembro; SHALL NOT incluir datos de otra academia.

#### Scenario: [Int] Roles y aislamiento
- **WHEN** lo piden un STAFF, un VIEWER y un admin de A sobre la academia B, y B tiene pagos en el mes
- **THEN** responde 403, 403 y 404, y el recaudo de A no incluye nada de B
