## ADDED Requirements

### Requirement: Owners and admins delete a player
Borrar un jugador SHALL responder 204, quitar sus vínculos con acudientes y borrar de forma lógica a la persona con sus roles.

#### Scenario: [Int] Borrar un jugador
- **WHEN** un owner y un admin borran cada uno un jugador
- **THEN** responde 204, sus vínculos ya no existen, la búsqueda no lo muestra, su ficha responde 404 y las filas siguen en la base con `deleted_at`

### Requirement: Guardians left without players are deleted with the player
Cada acudiente que queda sin jugadores SHALL borrarse con su persona, salvo que sea jugador o tenga una autorización vigente.

#### Scenario: [Int] Acudientes al borrar un jugador
- **WHEN** se borra un jugador con un acudiente solo suyo, uno vinculado a otro jugador, uno que también es jugador y uno con una autorización vigente sobre sí
- **THEN** el primero se borra con su persona y los otros tres siguen igual

### Requirement: A player with active consents is not deleted
Un jugador con una autorización vigente sobre él SHALL recibir 409 `PLAYER_HAS_CONSENTS`.

#### Scenario: [Int] Jugador con autorizaciones
- **WHEN** se borra un jugador con una autorización vigente, y otro con una revocada
- **THEN** el primero responde 409 sin cambios y el segundo 204

### Requirement: Owners and admins delete a guardian without players
Borrar un acudiente sin vínculos SHALL responder 204 y borrar a la persona completa.

#### Scenario: [Int] Borrar un acudiente
- **WHEN** se borra un acudiente al que se le quitaron sus vínculos
- **THEN** responde 204 y el acudiente y su persona tienen `deleted_at`

### Requirement: A guardian in use is not deleted
Un acudiente vinculado SHALL recibir 409 `GUARDIAN_IN_USE`; uno con una autorización vigente que dio o sobre él, 409 `GUARDIAN_HAS_CONSENTS`.

#### Scenario: [Int] Acudiente en uso
- **WHEN** se borra un acudiente vinculado, y otro sin vínculos con una autorización vigente
- **THEN** responden 409 con su código y nada cambia

### Requirement: A person with the other role is not deleted
Un jugador que es acudiente de otro jugador, o un acudiente que es jugador, SHALL recibir 409 `PERSON_HAS_OTHER_ROLE`.

#### Scenario: [Int] Persona con los dos roles
- **WHEN** se borra un jugador adulto que es acudiente de su hermano, y como acudiente a un jugador sin vínculos de acudiente
- **THEN** los dos responden 409 y nada cambia

### Requirement: Only owners and admins delete
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`, y la base SHALL impedirles modificar acudientes.

#### Scenario: [Int] Sin permiso para borrar
- **WHEN** STAFF y VIEWER borran un jugador y un acudiente por la API, y modifican `guardians` por SQL como `app_api`
- **THEN** responde 403, por SQL cambian cero filas y nada cambia

### Requirement: Deletes are isolated between academies
Nadie SHALL borrar jugadores ni acudientes de otra academia: 404.

#### Scenario: [Int] Aislamiento del borrado
- **WHEN** un admin de A borra un jugador y un acudiente de B, por la ruta de A, por la de B y por SQL
- **THEN** recibe 404 o cero filas, y B no cambia

### Requirement: Missing or deleted people return 404
Un jugador o acudiente que no existe o ya está borrado SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] No existe o ya borrado
- **WHEN** se borra un id que no existe, un jugador ya borrado y un acudiente ya borrado
- **THEN** responden 404

### Requirement: A deleted person's document can be registered again
Después de borrar a una persona, SHALL poder registrarse otra con el mismo documento.

#### Scenario: [Int] Mismo documento otra vez
- **WHEN** se borra un jugador y se registra otro con su documento (HU-02.01)
- **THEN** responde 201

### Requirement: Deleting and linking at the same time leave no link to a deleted person
Borrar y vincular a la vez SHALL terminar sin vínculos con personas borradas.

#### Scenario: [Int] Borrar y vincular a la vez
- **WHEN** se borra un jugador mientras se le vincula un acudiente, y se borra un acudiente mientras se vincula a un jugador
- **THEN** ningún vínculo apunta a un jugador o acudiente borrado

### Requirement: Deleting and registering a consent at the same time leave no active consent of a deleted player
Borrar un jugador y registrar una autorización sobre él a la vez SHALL terminar sin autorización vigente de un jugador borrado.

#### Scenario: [Int] Borrar y autorizar a la vez
- **WHEN** se borra un jugador mientras se registra una autorización sobre él
- **THEN** o el jugador sigue con la autorización, o está borrado y no hay autorización vigente

### Requirement: A failed delete changes nothing
Si guardar falla, SHALL no cambiar nada.

#### Scenario: [Int] Fallo al borrar
- **WHEN** guardar falla después de quitar los vínculos
- **THEN** el jugador, la persona, los acudientes y los vínculos siguen igual

### Requirement: Deletes are audited without personal data
Cada borrado SHALL dejar en `audit_logs` quién y cuándo, sin datos personales.

#### Scenario: [Int] Historial del borrado
- **WHEN** se borra un jugador con un acudiente solo suyo
- **THEN** `audit_logs` tiene filas de jugador, persona, acudiente y vínculos con el autor y la fecha, y los datos personales aparecen como `[REDACTED]`
