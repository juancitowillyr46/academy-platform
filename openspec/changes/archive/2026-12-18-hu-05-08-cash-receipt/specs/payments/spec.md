## Purpose

Registrar los pagos tal como llegan, repartidos entre cobros, consultarlos, revertirlos y entregar un recibo de caja (EP-05).

## ADDED Requirements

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
