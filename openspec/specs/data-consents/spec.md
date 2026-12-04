# data-consents Specification

## Purpose

Registrar, ver y revocar autorizaciones de datos, sin que se puedan cambiar ni borrar (HU-02.02).

## Requirements

### Requirement: Linked guardians authorize for minors
OWNER, ADMIN y STAFF SHALL poder registrar la autorización GENERAL o IMAGES de un acudiente vinculado a un menor, con quién autoriza, sobre quién, propósito, versión, canal y fecha.

#### Scenario: [Int] Registrar
- **WHEN** cada rol registra una autorización
- **THEN** responde 201 con `Location` y todos los datos quedan guardados

### Requirement: Unlinked guardians cannot authorize
Un acudiente no vinculado al menor SHALL responder 409 `GUARDIAN_NOT_LINKED` sin guardar nada.

#### Scenario: [Int] Acudiente no vinculado
- **WHEN** autoriza el acudiente de otro jugador
- **THEN** responde 409 y no se guarda

### Requirement: Consents are revoked, never deleted
Revocar SHALL guardar `revoked_at` sin borrar. Repetirlo SHALL responder 200 sin cambios.

#### Scenario: [Int] Revocar
- **WHEN** un owner revoca, repite, y dos revocan otra a la vez
- **THEN** todas responden 200, la primera fecha se conserva y hay un cambio en el historial por autorización

### Requirement: Consent permissions
VIEWER SHALL NOT registrar, ver ni revocar; STAFF SHALL NOT revocar: 403 `INSUFFICIENT_ROLE`. La base SHALL impedirlo.

#### Scenario: [Int] Sin permiso
- **WHEN** VIEWER y STAFF lo intentan por la API y por SQL como `app_api`
- **THEN** responde 403 y la base no muestra ni cambia filas

### Requirement: Consents are isolated between academies
Nadie SHALL ver, usar ni cambiar personas o autorizaciones de otra academia: 404.

#### Scenario: [Int] Aislamiento
- **WHEN** A registra, lista y revoca en B, y usa personas y autorizaciones de B desde A
- **THEN** recibe 404 y B no cambia

### Requirement: Unknown people and consents are not found
Personas o autorizaciones inexistentes SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] Inexistentes
- **WHEN** se registra, lista y revoca con ids inventados
- **THEN** responde 404

### Requirement: Adults authorize for themselves
Un adulto SHALL autorizar solo por sí mismo; otra persona SHALL recibir 409 `GUARDIAN_NOT_LINKED`. Sin fecha de nacimiento SHALL tratarse como adulto. Un menor SHALL NOT autorizar.

#### Scenario: [Int] Adultos
- **WHEN** un jugador adulto y un acudiente autorizan por sí mismos, otro autoriza por ellos, y un menor por sí mismo
- **THEN** los dos primeros responden 201 y los demás 409

### Requirement: Active consents are not repeated
Una autorización vigente igual SHALL responder 409 `CONSENT_ALREADY_EXISTS`, también con dos peticiones a la vez. Otro propósito o versión SHALL permitirse.

#### Scenario: [Int] Repetida
- **WHEN** se repite, se envían dos a la vez y se cambia la versión
- **THEN** las repetidas responden 409, queda una vigente por versión

### Requirement: Revoked consents can be granted again
Después de revocar SHALL poderse autorizar de nuevo.

#### Scenario: [Int] Autorizar de nuevo
- **WHEN** se revoca y se registra la misma
- **THEN** responde 201 y hay dos filas, una vigente

### Requirement: Consents are listed by person
La lista SHALL mostrar las vigentes y revocadas de una persona, paginada, la más reciente primero.

#### Scenario: [Int] Lista
- **WHEN** se piden las de una persona con dos autorizaciones
- **THEN** aparecen ambas, en orden, y la paginación funciona

### Requirement: Consent data is validated
Un dato faltante o mal escrito, o HEALTH, SHALL responder 400 `VALIDATION_ERROR` con el campo.

#### Scenario: [Int] Datos inválidos
- **WHEN** se envía cada caso
- **THEN** responde 400 con el campo y no se guarda

### Requirement: Saved consents are immutable
La base SHALL permitir solo agregar `revoked_at` una vez, y `app_api` SHALL NOT borrar.

#### Scenario: [Int] Inmutable
- **WHEN** se cambia cada dato, se cambia una revocación y se borra
- **THEN** la base lo rechaza

### Requirement: Consent changes are audited
El registro y la revocación SHALL quedar en `audit_logs` con su autor.

#### Scenario: [Int] Historial
- **WHEN** un staff registra y un owner revoca
- **THEN** hay un CREATE del staff y un UPDATE del owner
