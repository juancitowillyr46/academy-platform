# Spec Delta

## ADDED Requirements

### Requirement: Player profile has the date the player joined
La ficha (`GET /players/{playerId}`) SHALL traer `joinedAt` (fecha ISO en que entró a la academia) para todos los roles.

#### Scenario: [Int] Fecha de ingreso en la ficha
- **WHEN** cada rol pide la ficha de un jugador que entró a la academia el 2026-01-01
- **THEN** todos, también el viewer, reciben `joinedAt` «2026-01-01»

### Requirement: Owners and admins correct the date the player joined
OWNER y ADMIN SHALL poder cambiar `joinedAt` con `PATCH /players/{playerId}`; una fecha futura o anterior al nacimiento SHALL responder 400 `VALIDATION_ERROR` en `joinedAt`, y lo que no se envía SHALL NOT cambiar.

#### Scenario: [Int] Corregir la fecha de ingreso
- **WHEN** un admin envía solo `joinedAt` con una fecha de hace tres años, luego una fecha de mañana y luego una anterior al nacimiento
- **THEN** la primera responde 200 y se guarda sin cambiar el estado; las otras dos responden 400 `VALIDATION_ERROR` en `joinedAt` y nada cambia

#### Scenario: [Int] Aislamiento de la fecha de ingreso
- **WHEN** un admin de A envía `joinedAt` a un jugador de B por la ruta de A y por la de B
- **THEN** recibe 404 y el jugador de B no cambia

### Requirement: Lists carry first and last names
Each item of `GET /players` SHALL include `firstName` and `lastName`.

#### Scenario: [Int] Nombres y apellidos separados
- **WHEN** a member lists players
- **THEN** each item has `firstName` and `lastName` besides `fullName`

## MODIFIED Requirements

### Requirement: The status is validated
`status` y `joinedAt` SHALL ser opcionales, pero al menos uno SHALL enviarse; sin ninguno SHALL responder 400 `VALIDATION_ERROR`; un estado fuera de la lista SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Unit] Estado requerido
- **WHEN** se valida sin estado ni fecha de ingreso
- **THEN** es inválido

#### Scenario: [Int] Estado inválido
- **WHEN** se envía vacío, y con un estado fuera de la lista
- **THEN** responde 400 `VALIDATION_ERROR` y nada cambia
