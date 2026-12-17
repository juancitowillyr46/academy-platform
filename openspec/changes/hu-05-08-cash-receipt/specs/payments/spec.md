## Purpose

Registrar los pagos tal como llegan, repartidos entre cobros, consultarlos, revertirlos y entregar un recibo de caja (EP-05).

## ADDED Requirements

### Requirement: A payment has a cash receipt in PDF
`GET /payments/{paymentId}/receipt` SHALL responder un PDF con el nombre de la academia, razón social y NIT, «Recibo de caja N.º» y el número, la fecha elegida con la hora del registro, recibido de, medio, referencia, valor, cada abono con jugador, concepto y saldo, el total pendiente, quién registró, el pie de recibo y «Este documento no es factura de venta.».

#### Scenario: [Int] Recibo
- **WHEN** se pide el recibo de un pago con dos abonos
- **THEN** 200 `application/pdf`, archivo `recibo-000124.pdf`, y el texto del PDF contiene cada uno de esos datos

### Requirement: A reversed payment has a voided receipt
El recibo de un pago revertido SHALL decir «RECIBO ANULADO» con la fecha, quién lo revirtió y el motivo, y SHALL omitir el total pendiente.

#### Scenario: [Int] Recibo anulado
- **WHEN** se pide el recibo de un pago revertido
- **THEN** el texto contiene «RECIBO ANULADO», la fecha, el nombre y el motivo, y no «Total que queda pendiente»

### Requirement: The receipt uses the data kept at payment time
Saldos, total pendiente y nombre de quien registró SHALL ser los guardados al pagar; razón social, NIT y pie SHALL ser los vigentes.

#### Scenario: [Int] Datos guardados y vigentes
- **WHEN** después del pago se registra otro abono al mismo cobro y el owner cambia la razón social
- **THEN** el recibo muestra el saldo original y la razón social nueva

### Requirement: Staff gets the receipt without reading the legal profile
STAFF SHALL obtener el recibo con la razón social y el NIT aunque no pueda leer los datos legales; VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`; un pago de otra academia, 404.

#### Scenario: [Int] Roles y aislamiento
- **WHEN** STAFF pide un recibo, VIEWER pide el mismo y ADMIN de A pide uno de B
- **THEN** STAFF recibe el PDF con razón social y NIT, VIEWER 403 y ADMIN 404

### Requirement: An academy without legal data still gets receipts
Sin datos legales, el recibo SHALL salir sin la línea de razón social y NIT.

#### Scenario: [Int] Sin datos legales
- **WHEN** se pide el recibo en una academia sin datos legales
- **THEN** 200 con el PDF, sin razón social ni NIT

### Requirement: Receipt values are written like the app
Los valores SHALL escribirse «$ 100.000», las fechas «05/12/2026, 7:10 p. m.» en la zona horaria de la academia y el número con 6 dígitos.

#### Scenario: [Unit] Formato
- **WHEN** se formatean 100000, una hora UTC y el número 124
- **THEN** dan «$ 100.000», la hora local de la academia y «000124»
