# Spec Delta

## ADDED Requirements

### Requirement: Player document availability uses live academy players
La consulta SHALL contar solo jugadores vigentes de la academia con el mismo tipo y número normalizado, excluyendo `exceptPlayerId`, acudientes que no juegan y borrados (criterio 1).

#### Scenario: [Int] Disponibilidad exacta de jugadores
- **WHEN** OWNER, ADMIN y STAFF consultan un documento con distintas combinaciones de roles, borrado y exclusión
- **THEN** solo otro jugador vigente con el tipo y número consultados devuelve `{ inUse: true, otherType: null }`

### Requirement: Player documents under another type are advisory
Sin coincidencia exacta, la consulta SHALL devolver un tipo distinto presente o `null` si nadie tiene el número (criterio 2).

#### Scenario: [Int] Otro tipo y número libre
- **WHEN** se consulta TI con un número registrado como RC, con varios tipos y después uno libre
- **THEN** devuelve `inUse: false` y respectivamente un tipo existente o `null`

### Requirement: Player document checks disclose no personal data
La consulta SHALL devolver solo `inUse` y `otherType`, permitir OWNER, ADMIN y STAFF, rechazar VIEWER con 403 y tipo o número inválidos con 400 `VALIDATION_ERROR` (criterio 3).

#### Scenario: [Int] Privacidad, validación y aislamiento del documento
- **WHEN** se consulta con VIEWER, datos inválidos y el token de A buscando jugadores de B
- **THEN** no hay datos personales, VIEWER recibe 403, los inválidos 400 y A no ve B; acceder a la ruta de B responde 404

### Requirement: Duplicate player registrations use a player specific message
Inscribir un jugador existente SHALL conservar 409 `DOCUMENT_ALREADY_EXISTS` y decir «Existe un jugador con ese documento.»; corregir una persona conserva su mensaje (criterio 4).

#### Scenario: [Int] Inscripción repetida
- **WHEN** se inscribe con el documento de un jugador existente
- **THEN** responde 409 `DOCUMENT_ALREADY_EXISTS` con «Existe un jugador con ese documento.»
