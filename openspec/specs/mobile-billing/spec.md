# mobile-billing Specification

## Purpose

Configurar desde el celular lo que la academia cobra: conceptos y paquetes (HU-04.01, HU-04.02).

## Requirements

### Requirement: Configurar conceptos en el móvil
«Academia» SHALL ofrecer «Conceptos y paquetes» solo a OWNER y ADMIN, para crear, editar, desactivar y borrar conceptos.

#### Scenario: [M] Flujo del admin
- **WHEN** un admin crea, edita, desactiva y borra un concepto, y un staff abre «Academia»
- **THEN** el admin ve cada cambio en la lista y el staff no ve la opción

### Requirement: Configurar paquetes en el móvil
OWNER y ADMIN SHALL poder crear, editar, desactivar y borrar paquetes con sus conceptos.

#### Scenario: [M] Flujo del admin
- **WHEN** un admin crea un paquete con tres conceptos, lo edita, lo desactiva y lo borra
- **THEN** ve cada cambio en la pestaña de paquetes

### Requirement: The Cobros tab shows who owes
La pestaña «Cobros» SHALL mostrar lo vencido de la academia con cuántos acudientes, lo recibido hoy con cuántos pagos, y «Vencidos» del que más debe al que menos, con jugadores, qué deben, valor y días del vencimiento más viejo; tocar uno SHALL abrir su ficha.

#### Scenario: [M] Vencidos
- **WHEN** un admin abre «Cobros» con acudientes vencidos y toca el primero
- **THEN** ve los totales y la lista en orden (boceto 14) y se abre la ficha de ese acudiente

### Requirement: The Cobros tab shows today's payments
«Pagos de hoy» SHALL listar los pagos del día del más reciente al más antiguo, con acudiente, hora, medio y valor, y los revertidos marcados.

#### Scenario: [M] Pagos de hoy
- **WHEN** el admin cambia a «Pagos de hoy» en un día con pagos y uno revertido
- **THEN** ve la lista del boceto 14b, con el revertido marcado y sin sumar en lo recibido

### Requirement: The player file shows what is pending
La sección «Inscripción» de la ficha del jugador SHALL mostrar lo pendiente por pagar, cuántos cobros y cuántos vencidos, y «Ver movimientos», también para un jugador inactivo o sin inscripción que deba algo.

#### Scenario: [M] Ficha del jugador
- **WHEN** se abre la ficha de un jugador con 3 cobros, 2 vencidos, y la de un jugador inactivo que debe uno
- **THEN** las dos muestran lo pendiente como el boceto 5, sin «Registrar pago», y «Ver movimientos» abre la lista

### Requirement: Player movements list charges and payments
Movimientos SHALL mostrar en «Cobros» los pendientes o todos, con vencimiento, valor, lo que falta en un abono y el estado, con «Todos» del vencimiento más nuevo al más viejo y sin anulados; y en «Pagos» fecha, medio, quién pagó, valor y los revertidos marcados.

#### Scenario: [M] Movimientos
- **WHEN** se abren los movimientos de un jugador con cobros pagados, abonados y vencidos, y un pago revertido
- **THEN** las dos pestañas se ven como los bocetos 6 y 6b

### Requirement: The guardian file shows the account statement
La ficha del acudiente SHALL mostrar «Lo que debe» con el total y lo vencido y, debajo, dos pestañas con una lista a la vez: «Pendientes (n)», que abre primero, con los cobros pendientes por jugador, y «Últimos pagos».

#### Scenario: [M] Ficha del acudiente
- **WHEN** se abre la ficha de una acudiente con dos jugadores que deben
- **THEN** se ve como los bocetos 10 y 10c, sin «Registrar pago»

### Requirement: Overdue texts are short and exact
La lista de vencidos SHALL decir cada jugador con lo que debe y los días desde el vencimiento más viejo, contados con la fecha de la academia; el resumen SHALL abreviar los valores desde un millón.

#### Scenario: [Unit] Textos
- **WHEN** Martín debe 2 mensualidades, Tomás una mensualidad y un uniforme, el vencimiento más viejo fue hace 35 días o hace 1, y lo vencido es $2.800.000 o $420.000
- **THEN** dice «Martín, 2 mensualidades», «Tomás, mensualidad y uniforme», «35 días», «1 día», «$ 2,8 M» y «$ 420.000»

### Requirement: Viewers see no money
VIEWER SHALL no ver la pestaña «Cobros» ni la información de cobros de las fichas.

#### Scenario: [M] VIEWER
- **WHEN** un VIEWER entra a la app y abre una ficha de jugador y una de acudiente
- **THEN** no hay pestaña «Cobros» ni secciones de dinero

### Requirement: Charges screens follow 6.5
Las pantallas SHALL mostrar carga hasta tener los datos, estado vacío sin cobros o pagos, y los errores de la API con su mensaje en español.

#### Scenario: [M] Estados
- **WHEN** se abre «Cobros» en una academia sin deudas ni pagos hoy, y con la API caída
- **THEN** se ven la carga, los estados vacíos y el mensaje de error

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
