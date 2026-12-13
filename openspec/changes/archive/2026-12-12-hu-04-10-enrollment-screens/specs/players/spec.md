## ADDED Requirements

### Requirement: Players can be filtered by missing charges
`withoutCharges=true` SHALL devolver los jugadores ACTIVE sin ítems recurrentes vigentes ni cobros no anulados.

#### Scenario: [Int] Filtro
- **WHEN** hay jugadores con cobros, con cobros anulados, inscritos sin cobros, sin inscripción e inactivos
- **THEN** salen los anulados, los sin cobros y los sin inscripción activos, con total y páginas correctos

#### Scenario: [Int] Roles y aislamiento
- **WHEN** lo pide un VIEWER, y otra academia tiene jugadores sin cobros
- **THEN** 403 INSUFFICIENT_ROLE y ningún dato ajeno
