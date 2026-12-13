## ADDED Requirements

### Requirement: Players and guardians with charges are not deleted
Un jugador con cobros no anulados SHALL responder 409 PLAYER_IN_USE y un acudiente responsable de alguno 409 GUARDIAN_IN_USE. Sin ellos, el borrado SHALL cerrar la inscripción como ENDED.

#### Scenario: [Int] Con cobros
- **WHEN** se borra un jugador con cobros, y un acudiente ya desvinculado que responde por alguno
- **THEN** 409 y nada cambia

#### Scenario: [Int] Sin cobros
- **WHEN** se borra un jugador inscrito sin cobros
- **THEN** 204 y su inscripción queda ENDED con fecha de hoy
