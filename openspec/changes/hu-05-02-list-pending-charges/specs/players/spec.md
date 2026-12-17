## ADDED Requirements

### Requirement: Player balance comes from charges
El `balance` de `GET /players/{playerId}` SHALL salir de los cobros del jugador (`{ pending, pendingCount, overdue, overdueCount }`) y SHALL venir vacío para VIEWER.

#### Scenario: [Int] Saldo real
- **WHEN** se abre la ficha de un jugador con cobros pendientes, como ADMIN y como VIEWER
- **THEN** ADMIN recibe los valores reales y VIEWER recibe `balance` vacío
