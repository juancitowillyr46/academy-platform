## ADDED Requirements

### Requirement: Enrolling has a charges step
«Inscribir» SHALL tener un paso 3 para elegir paquete, conceptos o dejar los cobros para después.

#### Scenario: [Unit] Petición
- **WHEN** se arma con paquete, con conceptos y con «Definir los cobros después»
- **THEN** una sola llamada de registro con el `enrollment` correcto

#### Scenario: [M] Paso 3
- **WHEN** completo los tres pasos
- **THEN** queda inscrito y la ficha dice «Jugador inscrito»

### Requirement: Errors of the third step stay there
Un error del paso 3 SHALL verse en él sin perder lo escrito.

#### Scenario: [M] Error
- **WHEN** el paquete dejó de estar disponible
- **THEN** vuelvo al paso 3 con el mensaje
