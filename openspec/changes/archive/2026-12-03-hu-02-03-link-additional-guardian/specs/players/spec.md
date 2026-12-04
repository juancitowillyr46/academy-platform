## ADDED Requirements

### Requirement: Staff link an additional guardian
OWNER, ADMIN y STAFF SHALL poder vincular otro acudiente a un jugador. SHALL quedar secundario y el principal SHALL NOT cambiar.

#### Scenario: [Int] Segundo acudiente
- **WHEN** cada rol vincula un acudiente nuevo
- **THEN** responde 201 con `Location` y el vínculo tiene `isPrimary = false`; el principal es el mismo

### Requirement: A guardian is linked once per player
Un acudiente ya vinculado al jugador, aunque sea el principal, SHALL responder 409 `GUARDIAN_ALREADY_LINKED` sin cambios.

#### Scenario: [Int] Vínculo repetido
- **WHEN** se vincula otra vez al principal y al secundario, por documento y por id
- **THEN** responde 409 y nada cambia

### Requirement: Linking reuses existing people
Una persona con el mismo documento, o un `existingGuardianId`, SHALL reutilizarse sin cambiar sus datos.

#### Scenario: [Int] Reutilizar al vincular
- **WHEN** se vincula por documento y por id a quien ya es acudiente de otro jugador, y por documento a un adulto que solo es jugador
- **THEN** no hay personas nuevas, sus datos son iguales y el adulto gana el rol de acudiente

### Requirement: Viewers cannot link guardians
Un VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE` y la base SHALL impedirle insertar el vínculo.

#### Scenario: [Int] VIEWER no vincula
- **WHEN** un VIEWER vincula por la API y por SQL como `app_api`
- **THEN** responde 403 y la base rechaza la escritura

### Requirement: Guardian links are isolated between academies
Nadie SHALL vincular jugadores o acudientes de otra academia: 404.

#### Scenario: [Int] Aislamiento de vínculos
- **WHEN** A usa la ruta de B, un jugador de B, un acudiente de B, y lee y escribe por SQL un vínculo de B
- **THEN** recibe 404, cero filas o error, y B no cambia

### Requirement: Linking needs a known player and guardian
Un jugador inexistente, o un `existingGuardianId` inexistente o que no es acudiente, SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] Jugador o acudiente inexistente
- **WHEN** se envía cada caso
- **THEN** responde 404 y no se crea nada

### Requirement: Guardian link data is validated
Un dato faltante o mal escrito, o un id junto con datos de la persona, SHALL responder 400 `VALIDATION_ERROR` con el campo.

#### Scenario: [Unit] Formatos del acudiente
- **WHEN** se valida cada dato mal escrito
- **THEN** falla ese campo

#### Scenario: [Int] Datos del acudiente inválidos
- **WHEN** se envían por la API
- **THEN** responde 400 con el campo y no se crea nada

### Requirement: An additional guardian is another adult
`SELF`, la misma persona como jugador y acudiente, o un acudiente que se sabe menor de 18 años SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Unit] SELF no se permite
- **WHEN** se valida `SELF`
- **THEN** falla `relationship`

#### Scenario: [Int] Menor o la misma persona
- **WHEN** se envía un menor guardado y el mismo jugador, por documento y por id
- **THEN** responde 400 y no se crea nada

### Requirement: Notifications are on unless turned off
`receivesNotifications` SHALL guardarse como se envía; sin enviarlo SHALL quedar en `true`.

#### Scenario: [Int] Avisos
- **WHEN** se vincula con `false` y sin el campo
- **THEN** se guardan `false` y `true`

### Requirement: Players of any status accept guardians
Un jugador inactivo o graduado SHALL aceptar acudientes.

#### Scenario: [Int] Estado del jugador
- **WHEN** se vincula a un jugador de cada estado
- **THEN** responde 201

### Requirement: Concurrent links do not duplicate
Dos peticiones iguales a la vez SHALL dejar un solo vínculo.

#### Scenario: [Int] Vínculos a la vez
- **WHEN** dos peticiones iguales llegan a la vez, con un acudiente nuevo y con uno existente
- **THEN** una responde 201, la otra 409 y hay un vínculo

### Requirement: Linking is all or nothing
Un fallo al guardar SHALL NOT dejar datos a medias.

#### Scenario: [Int] Fallo al vincular
- **WHEN** la base rechaza el vínculo
- **THEN** no quedan persona, rol ni historial nuevos

### Requirement: Linking hides personal data in the audit log
El vínculo SHALL quedar en `audit_logs` con su autor, sin valores personales.

#### Scenario: [Int] Historial del vínculo
- **WHEN** se vincula un acudiente nuevo
- **THEN** hay filas CREATE con su autor y ningún nombre, documento, celular o correo

### Requirement: Linking needs a session
Una petición sin sesión SHALL responder 401.

#### Scenario: [Int] Vincular sin sesión
- **WHEN** se vincula sin token
- **THEN** responde 401 `UNAUTHENTICATED`
