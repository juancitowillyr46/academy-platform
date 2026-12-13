## ADDED Requirements

### Requirement: Enrollment section in the player file
La ficha SHALL mostrar la sección «Inscripción» sin saldo ni pagos.

#### Scenario: [M] Con y sin cobros
- **WHEN** abro la ficha de un inscrito con cobros y de uno sin ellos
- **THEN** veo paquete, inicio y día de cobro, o «Sin asignar» con «Asignar cobros»

### Requirement: An active player without enrollment can be enrolled
Un jugador activo sin inscripción SHALL poder inscribirse desde su ficha.

#### Scenario: [M] Sin inscripción
- **WHEN** abro su ficha y toco «Asignar cobros»
- **THEN** al guardar queda inscrito con sus cobros

### Requirement: Assigning charges shows what will be charged
«Asignar cobros» SHALL mostrar lo que se cobra al inicio, el total y lo que sigue cada mes.

#### Scenario: [Unit] Resumen
- **WHEN** se calcula con un paquete con promoción y con conceptos sueltos
- **THEN** líneas, total y meses siguientes coinciden con las reglas de HU-04.03

#### Scenario: [M] Asignar
- **WHEN** elijo, completo fecha y día y guardo
- **THEN** vuelvo a la ficha con los cobros asignados

### Requirement: Removing charges asks for a reason
«Quitar cobros» SHALL mostrar lo que se anula y exigir un motivo.

#### Scenario: [M] Quitar
- **WHEN** OWNER abre «Quitar cobros», escribe el motivo y confirma
- **THEN** la ficha queda sin cobros; STAFF no ve la opción

### Requirement: Viewers see no enrollment
Un VIEWER SHALL NOT ver la sección «Inscripción».

#### Scenario: [M] Viewer
- **WHEN** un VIEWER abre una ficha
- **THEN** no hay sección ni se pide la inscripción

### Requirement: Filter of players without charges
Buscar SHALL filtrar los jugadores activos sin cobros.

#### Scenario: [M] Filtro
- **WHEN** toco «Sin cobros»
- **THEN** veo solo esos jugadores; un VIEWER no ve el filtro

### Requirement: Enrollment screens follow the design system
Las pantallas SHALL seguir 6.5.

#### Scenario: [M] Forma
- **WHEN** uso los formularios
- **THEN** sin barra inferior, un botón principal deshabilitado hasta completar y errores en español
