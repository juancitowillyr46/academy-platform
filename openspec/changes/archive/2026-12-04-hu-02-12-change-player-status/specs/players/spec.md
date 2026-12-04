## ADDED Requirements

### Requirement: Owners and admins change the status of a player
OWNER y ADMIN SHALL poder poner cualquier estado a un jugador, también volver a ACTIVE.

#### Scenario: [Int] Cambiar el estado
- **WHEN** cada rol pasa un jugador por INACTIVE, GRADUATED y ACTIVE
- **THEN** responde 200 con `{ id, status }` y el estado guardado es el pedido

### Requirement: The same status changes nothing
Pedir el estado que ya tiene SHALL responder 200 sin cambios.

#### Scenario: [Int] Mismo estado
- **WHEN** se pide ACTIVE a un jugador activo
- **THEN** responde 200, la fila es igual y `audit_logs` no tiene filas nuevas

### Requirement: Only owners and admins change the status
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE` y la base SHALL impedirles modificar jugadores.

#### Scenario: [Int] Sin permiso para cambiar el estado
- **WHEN** STAFF y VIEWER cambian el estado por la API y por SQL como `app_api`
- **THEN** responde 403, por SQL cambian cero filas y el jugador sigue igual

### Requirement: Status changes are isolated between academies
Nadie SHALL cambiar jugadores de otra academia: 404.

#### Scenario: [Int] Aislamiento del estado
- **WHEN** un admin de A cambia un jugador de B, por la ruta de A, por la de B y por SQL
- **THEN** recibe 404 o cero filas, y B no cambia

### Requirement: Changing the status needs a player
Un jugador inexistente, o una persona que no es jugador, SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] No es jugador
- **WHEN** el jugador no existe, o es un acudiente
- **THEN** responde 404

### Requirement: The status is validated
Un estado vacío SHALL responder 400 `VALIDATION_ERROR` con el campo; un valor fuera de la lista SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Unit] Estado requerido
- **WHEN** se valida sin estado
- **THEN** es inválido, con el campo `Status`

#### Scenario: [Int] Estado inválido
- **WHEN** se envía sin estado, y con un valor fuera de la lista
- **THEN** responde 400 `VALIDATION_ERROR` y nada cambia

### Requirement: Changing the status is all or nothing
Un fallo al guardar SHALL NOT cambiar nada.

#### Scenario: [Int] Fallo al cambiar el estado
- **WHEN** falla guardar el estado
- **THEN** responde 500, el estado es el mismo y `audit_logs` no tiene filas nuevas

### Requirement: Status changes are audited
`audit_logs` SHALL guardar el autor, la fecha y el estado antes y después.

#### Scenario: [Int] Historial del estado
- **WHEN** un admin pasa un jugador a GRADUATED
- **THEN** hay una fila UPDATE con el autor, el id del jugador y `status` de ACTIVE a GRADUATED

### Requirement: Changing the status needs a session
Sin sesión SHALL responder 401 `UNAUTHENTICATED`.

#### Scenario: [Int] Cambiar el estado sin sesión
- **WHEN** se cambia sin token
- **THEN** responde 401
