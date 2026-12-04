## ADDED Requirements

### Requirement: Owners and admins correct a person
OWNER y ADMIN SHALL poder corregir los datos de un jugador o un acudiente. Lo que no se envía SHALL NOT cambiar; el documento SHALL guardarse en mayúsculas.

#### Scenario: [Int] Corregir datos
- **WHEN** cada rol corrige todos los datos de un jugador, y solo el celular de un acudiente
- **THEN** responde 200 con los datos nuevos, el documento en mayúsculas, y lo no enviado sigue igual

### Requirement: A document belongs to one person
El documento de otra persona de la academia SHALL responder 409 `DOCUMENT_ALREADY_EXISTS` sin cambios, también a la vez.

#### Scenario: [Int] Documento repetido
- **WHEN** se corrige con el documento de otra persona, y dos personas se corrigen a la vez con el mismo documento
- **THEN** responde 409 y nada cambia; a la vez, una responde 200 y la otra 409

### Requirement: Guardians and grantors stay adults
Una fecha que vuelve menor a un acudiente (también de sí mismo) o a quien dio autorizaciones vigentes SHALL responder 409 `PERSON_MUST_BE_ADULT` sin cambios.

#### Scenario: [Int] Volver menor
- **WHEN** se corrige a menor la fecha de un acudiente, de un adulto que es su propio acudiente, y de quien dio una autorización vigente; y la de un jugador menor sin esos casos
- **THEN** las tres primeras responden 409 y nada cambia; la última responde 200

### Requirement: Corrections are validated
Un dato mal escrito, vacío, una fecha futura o anterior a 1900, o una petición sin datos SHALL responder 400 `VALIDATION_ERROR` con el campo.

#### Scenario: [Unit] Formatos de la corrección
- **WHEN** se valida cada campo con un valor inválido o vacío, y una petición sin datos
- **THEN** cada uno es inválido, con su campo

#### Scenario: [Int] Corrección inválida
- **WHEN** se envían esos datos por la API
- **THEN** responde 400 `VALIDATION_ERROR` con el campo y nada cambia

### Requirement: Only owners and admins correct people
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`.

#### Scenario: [Int] Sin permiso para corregir
- **WHEN** STAFF y VIEWER corrigen una persona
- **THEN** responde 403 y nada cambia

### Requirement: Corrections are isolated between academies
Nadie SHALL corregir personas de otra academia: 404.

#### Scenario: [Int] Aislamiento al corregir
- **WHEN** un admin de A corrige una persona de B, por la ruta de A y por la de B
- **THEN** responde 404 y B no cambia

### Requirement: Correcting needs a player or guardian
Una persona inexistente, o que no es jugador ni acudiente, SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] Persona inexistente
- **WHEN** la persona no existe, o solo es la ficha de un miembro
- **THEN** responde 404

### Requirement: Concurrent corrections keep both fields
Dos correcciones a la vez SHALL guardar los dos campos si son distintos; si es el mismo, SHALL ganar la última.

#### Scenario: [Int] Correcciones a la vez
- **WHEN** dos peticiones corrigen a la vez el nombre y el celular
- **THEN** ambas responden 200 y se guardan los dos datos

### Requirement: Correcting is all or nothing
Un fallo al guardar SHALL NOT cambiar nada.

#### Scenario: [Int] Fallo al corregir
- **WHEN** falla guardar la corrección
- **THEN** responde 500, la persona sigue igual y `audit_logs` no tiene filas nuevas

### Requirement: Corrections hide personal data in the audit log
`audit_logs` SHALL guardar el autor, la fecha y los nombres de los campos cambiados, con el valor oculto.

#### Scenario: [Int] Historial de la corrección
- **WHEN** un admin corrige nombre, documento y celular
- **THEN** hay una fila UPDATE con su autor y esos campos como `[REDACTED]`, sin los valores viejos ni nuevos

### Requirement: Correcting needs a session
Sin sesión SHALL responder 401 `UNAUTHENTICATED`.

#### Scenario: [Int] Corregir sin sesión
- **WHEN** se corrige sin token
- **THEN** responde 401
