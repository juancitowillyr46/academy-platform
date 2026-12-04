## ADDED Requirements

### Requirement: Owners and admins unlink a guardian
OWNER y ADMIN SHALL poder quitar un acudiente secundario: el vínculo SHALL borrarse y la persona, su rol y sus otros vínculos SHALL conservarse.

#### Scenario: [Int] Quitar un acudiente
- **WHEN** cada rol quita a un secundario que también es acudiente de otro jugador
- **THEN** responde 204, la ficha ya no lo muestra y su persona, su rol y su otro vínculo siguen

### Requirement: The primary guardian is not unlinked
Quitar al principal SHALL responder 409 `GUARDIAN_IS_PRIMARY` sin cambios.

#### Scenario: [Int] Quitar al principal
- **WHEN** se quita al principal
- **THEN** responde 409 y nada cambia

### Requirement: A guardian with active consents is not unlinked
Quien tiene una autorización vigente sobre el jugador SHALL recibir 409 `GUARDIAN_HAS_CONSENTS`; una revocada, o sobre otro jugador, SHALL NOT impedirlo.

#### Scenario: [Int] Autorizaciones vigentes
- **WHEN** se quita a un acudiente con una autorización vigente; luego se revoca y se quita; y se quita a otro que solo autorizó sobre otro jugador
- **THEN** la primera responde 409 sin cambios; las otras, 204

### Requirement: Only owners and admins unlink guardians
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE` y la base SHALL impedirles borrar vínculos.

#### Scenario: [Int] Sin permiso para quitar
- **WHEN** STAFF y VIEWER quitan un vínculo por la API y por SQL como `app_api`
- **THEN** responde 403, por SQL se borran cero filas y el vínculo sigue

### Requirement: Unlinking is isolated between academies
Nadie SHALL quitar vínculos de otra academia: 404.

#### Scenario: [Int] Aislamiento al quitar
- **WHEN** un admin de A usa la ruta de B, un jugador de B, un acudiente de B, y borra por SQL un vínculo de B
- **THEN** recibe 404 o cero filas, y B no cambia

### Requirement: Unlinking needs a known link
Un jugador inexistente, o un acudiente no vinculado a él, SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] Vínculo inexistente al quitar
- **WHEN** el jugador no existe, el acudiente no existe, es acudiente solo de otro jugador, o ya se quitó
- **THEN** responde 404

### Requirement: Unlinking and making primary at once keep one primary
Quitar a un acudiente mientras otro lo hace principal SHALL dejar al jugador con un solo principal.

#### Scenario: [Int] Quitar y hacer principal a la vez
- **WHEN** dos peticiones, una lo quita y otra lo hace principal, a la vez
- **THEN** hay un solo principal; si quedó principal, el vínculo sigue

### Requirement: Unlinking and consenting at once leave no stray consent
Quitar a un acudiente mientras registra una autorización sobre el jugador SHALL NOT dejar una autorización vigente de alguien no vinculado.

#### Scenario: [Int] Quitar y autorizar a la vez
- **WHEN** dos peticiones, una lo quita y otra registra su autorización, a la vez
- **THEN** o el vínculo sigue, o no hay autorización vigente suya

### Requirement: An unlinked guardian can be linked again
Un vínculo quitado SHALL poder crearse otra vez.

#### Scenario: [Int] Volver a vincular
- **WHEN** se quita a un acudiente y se vincula otra vez
- **THEN** responde 201

### Requirement: Unlinking is all or nothing
Un fallo al borrar SHALL dejar el vínculo igual.

#### Scenario: [Int] Fallo al quitar
- **WHEN** falla el borrado del vínculo
- **THEN** responde 500, el vínculo sigue y `audit_logs` no tiene filas nuevas

### Requirement: Unlinking is audited
`audit_logs` SHALL guardar el autor, la fecha y la fila completa, con sus dos ids, sin datos personales.

#### Scenario: [Int] Historial al quitar
- **WHEN** un admin quita un vínculo
- **THEN** hay una fila DELETE con el autor y la fila completa, sin nombres, documentos ni celulares

### Requirement: Unlinking needs a session
Sin sesión SHALL responder 401 `UNAUTHENTICATED`.

#### Scenario: [Int] Quitar sin sesión
- **WHEN** se quita un vínculo sin token
- **THEN** responde 401
