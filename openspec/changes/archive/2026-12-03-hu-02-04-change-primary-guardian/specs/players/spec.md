## ADDED Requirements

### Requirement: The primary guardian can be changed
OWNER y ADMIN SHALL poder marcar a un acudiente vinculado como principal. El anterior SHALL pasar a secundario en la misma operación y SHALL haber un solo principal.

#### Scenario: [Int] Cambiar el principal
- **WHEN** cada rol cambia el principal, de ida y de vuelta entre tres acudientes
- **THEN** responde 200 cada vez, el elegido es el único principal y los demás son secundarios

### Requirement: Guardian link data can be changed
El parentesco y los avisos SHALL guardarse si se envían; lo que no se envía SHALL NOT cambiar.

#### Scenario: [Int] Cambiar los datos del vínculo
- **WHEN** se envía solo `relationship`, y luego solo `receivesNotifications`
- **THEN** responde 200 y solo cambia el dato enviado; el principal es el mismo

### Requirement: Choosing the current primary changes nothing
Marcar al que ya es principal SHALL responder 200 sin cambios.

#### Scenario: [Int] Ya es principal
- **WHEN** se marca como principal al que ya lo es
- **THEN** responde 200, los vínculos son iguales y `audit_logs` no tiene filas nuevas

### Requirement: Only owners and admins change guardian links
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE` y la base SHALL impedirles modificar vínculos.

#### Scenario: [Int] Sin permiso para cambiar
- **WHEN** STAFF y VIEWER cambian un vínculo por la API y por SQL como `app_api`
- **THEN** responde 403, por SQL cambian cero filas y los vínculos son iguales

### Requirement: Guardian link changes are isolated between academies
Nadie SHALL cambiar vínculos de otra academia: 404.

#### Scenario: [Int] Aislamiento de cambios
- **WHEN** un admin de A usa la ruta de B, un jugador de B, un acudiente de B, y modifica por SQL un vínculo de B
- **THEN** recibe 404 o cero filas, y B no cambia

### Requirement: Changing needs a known link
Un jugador inexistente, o un acudiente no vinculado a él, SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] Vínculo inexistente
- **WHEN** el jugador no existe, el acudiente no existe, o es acudiente solo de otro jugador
- **THEN** responde 404 y nada cambia

### Requirement: Guardian link changes are validated
`isPrimary` en `false`, un dato inválido o una petición sin datos SHALL responder 400 `VALIDATION_ERROR` con el campo. Un valor fuera de la lista de parentescos SHALL responder 400 `VALIDATION_ERROR`; el campo no se indica.

#### Scenario: [Unit] Datos del cambio
- **WHEN** se valida `isPrimary` en `false`, un parentesco fuera de la lista y una petición vacía
- **THEN** cada uno es inválido, con su campo

#### Scenario: [Int] Cambio inválido
- **WHEN** se envían esos datos por la API
- **THEN** responde 400 `VALIDATION_ERROR` y nada cambia

### Requirement: SELF is not set or removed
Un parentesco SHALL NOT cambiar a `SELF` ni desde `SELF`: 400 `VALIDATION_ERROR`.

#### Scenario: [Unit] Cambio a SELF
- **WHEN** se valida `relationship` con `SELF`
- **THEN** es inválido

#### Scenario: [Int] Cambio desde SELF
- **WHEN** un jugador adulto es su propio acudiente y se cambia ese parentesco; y a otro acudiente se le pone `SELF`
- **THEN** responde 400 y nada cambia

### Requirement: A known minor is not made primary
Un acudiente que se sabe menor de 18 años SHALL NOT pasar a principal: 400 `VALIDATION_ERROR`.

#### Scenario: [Int] Principal menor
- **WHEN** se marca como principal a un acudiente con fecha de nacimiento de menor
- **THEN** responde 400 y el principal es el mismo

### Requirement: Concurrent primary changes keep one primary
Dos cambios de principal a la vez SHALL responder 200 y SHALL dejar un solo principal: el último que se guarda.

#### Scenario: [Int] Cambios a la vez
- **WHEN** dos peticiones eligen a dos acudientes distintos a la vez
- **THEN** ambas responden 200 y hay un solo principal, uno de los dos

### Requirement: Changing a guardian link is all or nothing
Un fallo al guardar SHALL NOT dejar datos a medias.

#### Scenario: [Int] Fallo al cambiar
- **WHEN** falla guardar el principal nuevo, después de quitar el anterior
- **THEN** responde 500, el principal es el mismo y `audit_logs` no tiene filas nuevas

### Requirement: Guardian link changes are audited
`audit_logs` SHALL guardar el autor, la fecha, los ids del jugador y del acudiente, y el antes y el después, sin datos personales.

#### Scenario: [Int] Historial del cambio
- **WHEN** un admin cambia el principal
- **THEN** hay una fila por cada vínculo cambiado, con el autor, los dos ids y el antes y el después, sin nombres, documentos ni celulares

### Requirement: Changing a guardian link needs a session
Sin sesión SHALL responder 401 `UNAUTHENTICATED`.

#### Scenario: [Int] Cambiar sin sesión
- **WHEN** se cambia un vínculo sin token
- **THEN** responde 401
