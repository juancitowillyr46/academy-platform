# Spec Delta

## ADDED Requirements

### Requirement: Members search guardians
`GET /guardians?search=` SHALL devolver la lista paginada de acudientes que coinciden por nombre (sin tildes ni mayúsculas, palabras en cualquier orden) o, para OWNER, ADMIN y STAFF, por número de documento, con `id`, `fullName`, `documentType`, `documentNumber`, `phone`, `playersCount`, `firstName`, `lastName` y `players` (`firstName` y `relationship` de cada jugador a cargo, del mayor al menor), ordenada por apellido, nombre e id.

#### Scenario: [Int] Buscar acudientes
- **WHEN** un staff busca «rios maria» en una academia con «María Ríos», acudiente de dos jugadores, y «Mario Pérez»
- **THEN** responde 200 con María Ríos, `playersCount` 2, el nombre y parentesco de sus dos jugadores del mayor al menor y los campos de paginación; un viewer recibe lo mismo de `players`, y ningún jugador de otra academia aparece

### Requirement: Exact document lookup is for those who register people
Con `documentType` y `documentNumber` juntos, OWNER, ADMIN y STAFF SHALL recibir ese acudiente o una lista vacía; VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`; enviar solo uno de los dos SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Int] Buscar por documento exacto
- **WHEN** un staff busca `CC` 1010 (registrado) y `CC` 9999 (no registrado), un viewer busca `CC` 1010 y un admin envía solo `documentNumber`
- **THEN** el staff recibe el acudiente y luego una lista vacía, el viewer 403 `INSUFFICIENT_ROLE` y el admin 400 `VALIDATION_ERROR`

### Requirement: Guardian profile
`GET /guardians/{guardianId}` SHALL devolver `id`, `fullName`, `documentType`, `documentNumber`, `phone`, `email` y sus jugadores a cargo con `playerId`, `fullName`, `relationship`, `isPrimary` y `receivesNotifications`, para todos los roles.

#### Scenario: [Int] Ficha del acudiente
- **WHEN** un admin pide la ficha de un acudiente principal de un jugador y secundario sin avisos de otro
- **THEN** responde 200 con su contacto y los dos jugadores, cada uno con su parentesco, si es principal y si recibe avisos

### Requirement: Player profile shows who receives notifications
La ficha del jugador SHALL traer `receivesNotifications` en cada acudiente.

#### Scenario: [Int] Avisos en la ficha del jugador
- **WHEN** se pide la ficha de un jugador con un acudiente con avisos y otro sin avisos
- **THEN** cada acudiente trae su `receivesNotifications`

### Requirement: Viewers see no guardian contact
Para VIEWER, la búsqueda y la ficha del acudiente SHALL traer `documentType`, `documentNumber`, `phone` y `email` en `null`, y `search` SHALL NOT encontrar por documento.

#### Scenario: [Int] Acudientes para VIEWER
- **WHEN** un viewer busca por el número de documento de un acudiente, luego por su nombre, y pide su ficha
- **THEN** la primera lista sale vacía y en las otras los cuatro datos llegan en `null`

### Requirement: Guardians are isolated and deleted ones are not found
Un acudiente borrado, de otra academia, o una persona que no es acudiente SHALL responder 404 `RESOURCE_NOT_FOUND`, y la búsqueda SHALL NOT incluirlo.

#### Scenario: [Int] Aislamiento de acudientes
- **WHEN** un admin de A busca el nombre y el documento de un acudiente de B y pide su ficha por la ruta de A y por la de B, y pide un acudiente borrado de A y un jugador de A como acudiente
- **THEN** la búsqueda sale vacía y cada ficha responde 404

#### Scenario: [Int] Búsqueda de acudientes sin sesión
- **WHEN** se busca o se pide una ficha de acudiente sin token
- **THEN** responde 401 `UNAUTHENTICATED`
