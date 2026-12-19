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

### Requirement: A payment has a cash receipt in PDF
`GET /payments/{paymentId}/receipt` SHALL responder un PDF tamaño carta con el nombre de la academia, razón social, NIT, dirección, municipio, teléfono y correo, «Recibo de caja N.º» y el número, la fecha elegida con la hora del registro, recibido de con su documento, el valor en letras y en números, medio, referencia, cada abono con jugador, concepto y saldo, el total pendiente, quién registró, el pie de recibo y «Este documento no es factura de venta.».

#### Scenario: [Int] Recibo
- **WHEN** se pide el recibo de un pago con dos abonos
- **THEN** 200 `application/pdf`, archivo `receipt-RC-000124.pdf`, y el texto del PDF contiene cada uno de esos datos

### Requirement: A reversed payment has a voided receipt
El recibo de un pago revertido SHALL decir «RECIBO ANULADO» con la fecha, quién lo revirtió y el motivo, y SHALL omitir el total pendiente.

#### Scenario: [Int] Recibo anulado
- **WHEN** se pide el recibo de un pago revertido
- **THEN** el texto contiene «RECIBO ANULADO», la fecha, el nombre y el motivo, y no «Total que queda pendiente»

### Requirement: The receipt uses the data kept at payment time
Saldos, total pendiente y nombre de quien registró SHALL ser los guardados al pagar; los datos de la academia y el nombre y documento del pagador SHALL ser los vigentes.

#### Scenario: [Int] Datos guardados y vigentes
- **WHEN** después del pago se registra otro abono al mismo cobro y el owner cambia la razón social
- **THEN** el recibo muestra el saldo original y la razón social nueva

### Requirement: Staff gets the receipt without reading the legal profile
STAFF SHALL obtener el recibo con la razón social y el NIT aunque no pueda leer los datos legales; VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`; un pago de otra academia, 404.

#### Scenario: [Int] Roles y aislamiento
- **WHEN** STAFF pide un recibo, VIEWER pide el mismo y ADMIN de A pide uno de B
- **THEN** STAFF recibe el PDF con razón social y NIT, VIEWER 403 y ADMIN 404

### Requirement: Receipts require the academy legal data
Sin datos legales, el pago SHALL registrarse igual, pero el recibo y el emisor SHALL responder 409 `LEGAL_PROFILE_REQUIRED`; al completarlos, los recibos de los pagos anteriores SHALL poder obtenerse.

#### Scenario: [Int] Sin datos legales
- **WHEN** en una academia sin datos legales se registra un pago, se pide su recibo y el emisor, y después el owner completa los datos y se pide de nuevo el recibo
- **THEN** el pago responde 201, el recibo y el emisor 409 `LEGAL_PROFILE_REQUIRED`, y al final el recibo responde 200 con razón social y NIT

### Requirement: The receipt issuer is available to money handlers
`GET /receipt-issuer` SHALL dar a OWNER, ADMIN y STAFF el nombre de la academia, la razón social, el NIT escrito y el pie, para mostrar el recibo en pantalla; VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`.

#### Scenario: [Int] Emisor
- **WHEN** STAFF y VIEWER piden el emisor
- **THEN** STAFF recibe `{ displayName, legalName, taxId, footer }` con «NIT 901.234.567-7» y VIEWER 403

### Requirement: Receipt values are written like the app
Los valores SHALL escribirse «$ 100.000», las fechas «05/12/2026, 7:10 p. m.» en la zona horaria de la academia, el número como «RC-000124» (prefijo fijo RC y 6 dígitos), el valor en letras en mayúsculas como «CIEN MIL PESOS M/CTE» y el municipio con su nombre DANE; un código DANE que no existe SHALL rechazarse al guardar los datos legales.

#### Scenario: [Unit] Formato
- **WHEN** se formatean 100000, una hora UTC, el número 124, el valor 1250500 en letras y el código 66001, y se validan los datos legales con el código 99999
- **THEN** dan «$ 100.000», la hora local de la academia, «RC-000124», «UN MILLÓN DOSCIENTOS CINCUENTA MIL QUINIENTOS PESOS M/CTE» y «Pereira», y el código 99999 no es válido

### Requirement: Payments are in whole pesos
El valor de un pago y el de cada abono SHALL ir en pesos enteros; con centavos SHALL responder 400 `VALIDATION_ERROR` y no guardar nada.

#### Scenario: [Int] Pago o abono con centavos
- **WHEN** se registra un pago de $80.000,50, o un pago de $80.000 repartido en abonos de $40.000,50 y $39.999,50
- **THEN** responden 400 `VALIDATION_ERROR`, nombran el campo y no se guarda ningún pago

### Requirement: The charges summary gives the academy date
`GET /charges/summary` SHALL incluir `today`, la fecha de hoy en la zona horaria de la academia.

#### Scenario: [Int] Hoy de la academia
- **WHEN** se pide el resumen cuando en la zona horaria de la academia es un día distinto al de UTC
- **THEN** `today` trae el día de la academia

### Requirement: Charges can be listed newest first
`GET /charges` con `newestFirst=true` SHALL ordenar del vencimiento más nuevo al más viejo, también entre páginas; sin él, SHALL mantener el orden del más viejo al más nuevo.

#### Scenario: [Int] Orden entre páginas
- **WHEN** se listan tres cobros con vencimientos distintos en páginas de dos, con `newestFirst=true` y sin él
- **THEN** la primera lista va del más nuevo al más viejo y la segunda al revés, sin repetir ni saltar cobros

### Requirement: A listed charge says who is responsible
Cada cobro de `GET /charges` SHALL traer `responsibleGuardianId`, el acudiente que responde por él.

#### Scenario: [Int] Responsable tras cambiar el principal
- **WHEN** cambia el acudiente principal de un jugador con cobros pendientes y se listan sus cobros
- **THEN** `responsibleGuardianId` sigue siendo el acudiente anterior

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
