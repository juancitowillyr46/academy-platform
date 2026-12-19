## ADDED Requirements

### Requirement: The responsible guardian pays by default
Las fichas del jugador y del acudiente SHALL mostrar «Registrar pago» cuando hay algo pendiente; SHALL abrir con el acudiente responsable como pagador, mostrar lo que debe y no dejar recibir más; «Cambiar» SHALL ofrecer solo acudientes vinculados a todos los jugadores que deben.

#### Scenario: [M] Pagador
- **WHEN** se abre «Registrar pago» desde la ficha de un jugador que cambió de acudiente principal, se escribe más de lo que debe y se toca «Cambiar»
- **THEN** paga el responsable, el valor se marca como inválido y la lista solo trae acudientes vinculados a todos los jugadores que deben

### Requirement: The app proposes the oldest debt first
Dado un valor, la app SHALL repartirlo de la deuda más vieja a la más nueva, también entre hermanos, y SHALL mostrar si cada cobro queda pagado, con abono o pendiente.

#### Scenario: [Unit] Reparto propuesto
- **WHEN** se reparten $100.000 entre cobros de $40.000 (octubre), $80.000 (noviembre) y $80.000 (diciembre de un hermano)
- **THEN** da $40.000, $60.000 y $0, con estados pagado, abono y pendiente

#### Scenario: [M] Reparto en pantalla
- **WHEN** se escribe el valor en el boceto 15
- **THEN** la lista «Así se aplica» cambia con cada valor

### Requirement: A custom split must add up
En «Repartir de otra forma», «Usar este reparto» SHALL habilitarse solo cuando la suma es igual a lo que paga y ningún cobro recibe más de lo que debe.

#### Scenario: [Unit] Reparto manual
- **WHEN** se valida un reparto que suma menos, uno que pasa el saldo de un cobro y uno correcto
- **THEN** solo el correcto es válido

#### Scenario: [M] Repartir de otra forma
- **WHEN** se escribe un reparto en el boceto 15b
- **THEN** el botón se habilita solo con un reparto válido y la pantalla anterior lo usa

### Requirement: A payment is sent once
Al registrar, la app SHALL usar la misma `Idempotency-Key` en todos los reintentos de ese intento, SHALL bloquear el botón mientras envía y SHALL abrir el recibo.

#### Scenario: [M] Doble toque y red
- **WHEN** se toca dos veces «Registrar pago» y se repite con la red cortada antes de la respuesta
- **THEN** queda un solo pago y se abre su recibo

### Requirement: The receipt is shared as a PDF
«Compartir recibo» SHALL descargar el PDF y abrir el menú del sistema para enviarlo; «Listo» SHALL volver a la ficha.

#### Scenario: [M] Compartir por WhatsApp
- **WHEN** se toca «Compartir recibo» en el boceto 15c y se elige WhatsApp
- **THEN** se envía el PDF `receipt-RC-000124.pdf`

### Requirement: Payment detail and reversal
Tocar un pago en «Pagos de hoy», en los movimientos o en la ficha del acudiente SHALL abrir su detalle. El detalle SHALL mostrar estado, recibo, fecha, medio, quién registró y a qué se aplicó, con «Ver y compartir recibo»; «Revertir pago» SHALL verse solo para owner y admin y SHALL pedir motivo y mostrar el valor del pago que se vuelve a deber; después, el recibo SHALL verse anulado.

#### Scenario: [M] Revertir
- **WHEN** un staff abre un pago, y un admin lo abre, lo revierte con motivo y abre el recibo
- **THEN** el staff no ve «Revertir pago»; el admin ve los bocetos 15d, 15e y 15f

### Requirement: Without legal data the app explains why there is no receipt
Sin datos legales, después de registrar SHALL mostrarse «Pago registrado» con el aviso «Para compartir recibos, el administrador(a) principal debe completar los datos legales», y al owner el enlace a «Datos legales»; igual en «Ver y compartir recibo».

#### Scenario: [M] Sin datos legales
- **WHEN** un staff registra un pago en una academia sin datos legales, y el owner abre ese pago
- **THEN** el staff ve el aviso sin enlace; el owner ve el enlace, completa los datos y después comparte el recibo

### Requirement: Payment screens follow 6.5
Las pantallas de formulario SHALL ir sin barra inferior, con un botón principal deshabilitado hasta completar y los errores de la API con su mensaje en español.

#### Scenario: [M] Formulario
- **WHEN** se deja vacío el medio o la fecha, y la API responde 409 `ALLOCATION_EXCEEDS_BALANCE`
- **THEN** el botón sigue deshabilitado y después se ve el mensaje en español
