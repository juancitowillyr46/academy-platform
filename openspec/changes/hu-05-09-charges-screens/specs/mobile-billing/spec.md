## ADDED Requirements

### Requirement: The Cobros tab shows who owes
La pestaña «Cobros» SHALL mostrar lo vencido de la academia con cuántos acudientes, lo recibido hoy con cuántos pagos, y «Vencidos» del que más debe al que menos, con jugadores, qué deben, valor y días del vencimiento más viejo; tocar uno SHALL abrir su ficha.

#### Scenario: [M] Vencidos
- **WHEN** un admin abre «Cobros» con acudientes vencidos y toca el primero
- **THEN** ve los totales y la lista en orden (boceto 14) y se abre la ficha de ese acudiente

### Requirement: The Cobros tab shows today's payments
«Pagos de hoy» SHALL listar los pagos del día del más reciente al más antiguo, con acudiente, hora, medio y valor; tocar uno SHALL abrir su detalle.

#### Scenario: [M] Pagos de hoy
- **WHEN** el admin cambia a «Pagos de hoy» y toca un pago
- **THEN** ve la lista del boceto 14b y se abre el detalle del pago (HU-05.10)

### Requirement: The player file shows what is pending
La sección «Inscripción» de la ficha del jugador SHALL mostrar lo pendiente por pagar, cuántos cobros y cuántos vencidos, «Ver movimientos» y «Registrar pago».

#### Scenario: [M] Ficha del jugador
- **WHEN** se abre la ficha de un jugador con 3 cobros, 2 vencidos
- **THEN** se ve como el boceto 5 y los dos enlaces abren movimientos y registrar pago

### Requirement: Player movements list charges and payments
Movimientos SHALL mostrar en «Cobros» los pendientes o todos, con vencimiento, valor, lo que falta en un abono y el estado; y en «Pagos» fecha, medio, quién pagó, valor y los revertidos marcados.

#### Scenario: [M] Movimientos
- **WHEN** se abren los movimientos de un jugador con cobros pagados, abonados y vencidos, y un pago revertido
- **THEN** las dos pestañas se ven como los bocetos 6 y 6b

### Requirement: The guardian file shows the account statement
La ficha del acudiente SHALL mostrar «Lo que debe» con el total y lo vencido, «Registrar pago», los cobros pendientes por jugador y los últimos pagos.

#### Scenario: [M] Ficha del acudiente
- **WHEN** se abre la ficha de una acudiente con dos jugadores que deben
- **THEN** se ve como el boceto 10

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
