## ADDED Requirements

### Requirement: Existing active players are enrolled
La migración SHALL inscribir sin cobros a cada jugador ACTIVE sin inscripción.

#### Scenario: [Int] Migración
- **WHEN** hay activos sin inscripción, uno ya inscrito, inactivos, graduados y borrados en dos academias
- **THEN** solo los primeros ganan una, en su academia, con inicio en su ingreso y día 5; aplicarla dos veces no duplica
