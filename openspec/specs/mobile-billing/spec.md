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
