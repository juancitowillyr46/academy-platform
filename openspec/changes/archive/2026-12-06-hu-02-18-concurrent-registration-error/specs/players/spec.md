# Spec Delta

## MODIFIED Requirements

### Requirement: Concurrent registrations do not duplicate
Dos registros a la vez SHALL NOT duplicar jugadores ni acudientes y SHALL NOT responder 500, aunque se repitan muchas veces seguidas.

#### Scenario: [Int] Mismo jugador
- **WHEN** dos peticiones registran al mismo jugador a la vez, 20 veces seguidas
- **THEN** en cada repetición una responde 201, la otra 409 `DOCUMENT_ALREADY_EXISTS`, y hay un jugador, una persona por documento y un vínculo

#### Scenario: [Int] Mismo acudiente
- **WHEN** dos peticiones registran jugadores distintos con el mismo acudiente nuevo a la vez, 20 veces seguidas
- **THEN** en cada repetición ambas responden 201 y hay un acudiente

## ADDED Requirements

### Requirement: Other database errors are not hidden
Un error de la base que no sea un registro duplicado ni un bloqueo por la carrera SHALL responder 500 sin datos internos y SHALL NOT convertirse en 409.

#### Scenario: [Int] Error de la base sin carrera
- **WHEN** la base rechaza el registro por otra causa
- **THEN** responde 500 con Problem Details sin SQL ni nombres internos
