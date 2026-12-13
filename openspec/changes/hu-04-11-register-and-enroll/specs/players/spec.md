## ADDED Requirements

### Requirement: Registration enrolls the player
El registro SHALL guardar jugador, acudiente, inscripción y cobros en una sola transacción.

#### Scenario: [Int] Registro con inscripción
- **WHEN** STAFF registra con un paquete
- **THEN** 201 con `enrollmentId` y la consulta trae sus cobros; al ajeno 404 y nada cambia

### Requirement: Registration without enrollment data still enrolls
Sin `enrollment`, SHALL quedar inscrito sin cobros, con inicio en su ingreso y día 5.

#### Scenario: [Int] Sin datos de inscripción
- **WHEN** se registra como antes
- **THEN** queda una inscripción sin cobros

### Requirement: A failed enrollment registers nobody
Un error de la inscripción SHALL NOT dejar ningún dato.

#### Scenario: [Int] Todo o nada
- **WHEN** el paquete no está disponible o un concepto o fecha es inválido
- **THEN** el error con el campo bajo `enrollment.` y ninguna fila nueva
