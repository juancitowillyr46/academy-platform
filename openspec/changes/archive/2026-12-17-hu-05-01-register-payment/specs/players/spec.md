## ADDED Requirements

### Requirement: A guardian who paid is not deleted
Un acudiente que hizo algún pago SHALL recibir 409 `GUARDIAN_IN_USE` al borrarlo, aunque ya no esté vinculado a jugadores.

#### Scenario: [Int] Acudiente con pagos
- **WHEN** se borra un acudiente sin vínculos que hizo un pago
- **THEN** 409 `GUARDIAN_IN_USE` y nada cambia
