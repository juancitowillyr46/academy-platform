## ADDED Requirements

### Requirement: Simultaneous position changes keep one complete set
Los cambios a la vez de las posiciones de un jugador SHALL responder 200 y SHALL dejar exactamente las posiciones de uno de ellos (HU-00.13, criterio 2).

#### Scenario: [Int] Posiciones a la vez
- **WHEN** 10 peticiones cambian a la vez las posiciones del mismo jugador con valores distintos
- **THEN** todas responden 200 y quedan las posiciones de una sola, con un solo principal

### Requirement: A player with payments is not deleted
Un jugador que hizo algún pago, o con algún pago aplicado a sus cobros, SHALL responder 409 `PLAYER_IN_USE` al borrarlo, aunque los pagos estén revertidos y los cobros anulados (HU-02.11, criterio 15).

#### Scenario: [Int] Jugador con pagos revertidos
- **WHEN** se revierte el pago y se quitan los cobros de un jugador que es su propio acudiente y de otro cuyo pago hizo su acudiente, y se borra a cada uno
- **THEN** los dos responden 409 `PLAYER_IN_USE`, y siguen el jugador, sus vínculos y su inscripción

### Requirement: A corrected birth date is not after the joined date
Corregir la fecha de nacimiento de un jugador con una posterior a su fecha de ingreso SHALL responder 400 `VALIDATION_ERROR` en `birthDate` sin cambios (HU-02.10, criterio 11).

#### Scenario: [Int] Nacimiento posterior al ingreso
- **WHEN** se corrige el nacimiento de un jugador con el día siguiente a su ingreso, y luego con el mismo día del ingreso
- **THEN** la primera responde 400 con el campo `birthDate` y nada cambia; la segunda responde 200
