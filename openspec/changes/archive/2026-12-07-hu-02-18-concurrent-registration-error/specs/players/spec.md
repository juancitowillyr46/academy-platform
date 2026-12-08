# Spec Delta

## ADDED Requirements

### Requirement: Registration survives a deadlock
Un registro de jugador cancelado por la base por un bloqueo mutuo SHALL reintentarse hasta cinco veces sin dejar registros a medias; si todos fallan SHALL responder 500 sin datos internos.

#### Scenario: [Int] Bloqueo mutuo al registrar
- **WHEN** la base cancela por bloqueo mutuo el primer intento de un registro, y en otro caso todos los intentos
- **THEN** el primero responde 201 con un solo jugador, persona por documento y vínculo; el segundo responde 500 sin datos internos y no guarda nada
