## MODIFIED Requirements

### Requirement: Inicio de la academia
El inicio SHALL mostrar los jugadores activos y los nuevos del mes, sin aviso de autorización, y el botón «Buscar jugador»; a quien maneja dinero SHALL mostrarle también cuántos están al día y cuántos tienen pagos vencidos. Nada pendiente de otras historias SHALL mostrarse.

#### Scenario: [M] Inicio con jugadores sin autorización
- **WHEN** un owner abre el inicio de una academia con jugadores sin autorización
- **THEN** ve el número de activos y el botón «Buscar jugador», sin aviso

#### Scenario: [M] Inicio por rol
- **WHEN** abren el inicio un STAFF y un VIEWER
- **THEN** STAFF ve los cuatro datos de jugadores (boceto 3b) y VIEWER solo activos y nuevos (boceto 3c), los dos sin el recaudo

## ADDED Requirements

### Requirement: Home shows the month's collection
A owner y admin, el inicio SHALL mostrar lo recibido en el mes, lo pagado de lo que vence en el mes con su barra y porcentaje, lo vencido de meses anteriores y el recaudo de los últimos 6 meses. Sin cobros en el mes SHALL NOT salir la barra ni el porcentaje; sin deuda anterior SHALL NOT salir esa fila.

#### Scenario: [M] Recaudo del mes
- **WHEN** un admin abre el inicio con pagos y cobros en el mes y deuda anterior, y toca «Vencido de meses anteriores»
- **THEN** lo ve como el boceto 3 y se abre Cobros

#### Scenario: [M] Sin cobros en el mes ni deuda anterior
- **WHEN** nada vence en el mes y no hay deuda anterior
- **THEN** ve lo recibido y los 6 meses, sin barra, porcentaje ni fila de vencido

### Requirement: The percentage never overstates
El porcentaje SHALL redondearse hacia abajo y SHALL existir solo si algo vence en el mes.

#### Scenario: [Unit] Porcentaje
- **WHEN** se ha pagado $2.900.000 de $4.100.000, $999.000 de $1.000.000, todo, o nada vence en el mes
- **THEN** da 70, 99, 100 y ninguno

### Requirement: Home stays up to date
El inicio SHALL pedir de nuevo los datos al volver a la pestaña y después de registrar o revertir un pago, con carga hasta tenerlos y los errores con su mensaje en español.

#### Scenario: [M] Después de un pago
- **WHEN** un admin registra un pago, vuelve al inicio, y luego lo abre con la API caída
- **THEN** lo recibido ya incluye el pago y, sin API, ve el mensaje de error con «Reintentar»
