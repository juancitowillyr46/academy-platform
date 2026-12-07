# Spec Delta

## ADDED Requirements

### Requirement: Player profile has the date the player joined
La ficha (`GET /players/{playerId}`) SHALL traer `joinedAt` (fecha ISO en que entró a la academia) para todos los roles.

#### Scenario: [Int] Fecha de ingreso en la ficha
- **WHEN** un owner y un viewer piden la ficha de un jugador registrado hoy
- **THEN** ambos reciben `joinedAt` con la fecha de hoy en la zona horaria de la academia

### Requirement: Owners and admins correct the date the player joined
OWNER y ADMIN SHALL poder cambiar `joinedAt` con `PATCH /players/{playerId}`; una fecha futura o anterior al nacimiento SHALL responder 400 `VALIDATION_ERROR` en `joinedAt`, y lo que no se envía SHALL NOT cambiar.

#### Scenario: [Int] Corregir la fecha de ingreso
- **WHEN** un admin envía solo `joinedAt` con una fecha de hace tres años, luego una fecha de mañana y luego una anterior al nacimiento
- **THEN** la primera responde 200 y se guarda sin cambiar el estado; las otras dos responden 400 `VALIDATION_ERROR` en `joinedAt` y nada cambia

#### Scenario: [Int] Aislamiento de la fecha de ingreso
- **WHEN** un admin de A envía `joinedAt` a un jugador de B por la ruta de A y por la de B
- **THEN** recibe 404 y el jugador de B no cambia

## MODIFIED Requirements

### Requirement: The status is validated
`status` y `joinedAt` SHALL ser opcionales, pero al menos uno SHALL enviarse; sin ninguno SHALL responder 400 `VALIDATION_ERROR`; un estado fuera de la lista SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Unit] Estado requerido
- **WHEN** se valida sin estado ni fecha de ingreso
- **THEN** es inválido

#### Scenario: [Int] Estado inválido
- **WHEN** se envía vacío, y con un estado fuera de la lista
- **THEN** responde 400 `VALIDATION_ERROR` y nada cambia
