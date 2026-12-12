## ADDED Requirements

### Requirement: Registration saves every enrollment field
El registro SHALL guardar en la misma transacción los datos opcionales del jugador: género, ingreso, celular, correo, posiciones, pie dominante y carné.

#### Scenario: [Int] Registro completo y aislado
- **WHEN** STAFF registra con todos los opcionales y otro jugador sin ninguno; un miembro de otra academia intenta registrar en esta
- **THEN** responden 201 y la ficha trae lo enviado (sin ingreso, el de hoy); al ajeno 404 y nada cambia

### Requirement: Optional registration data is validated
Un opcional mal escrito, posiciones que no cumplen sus reglas o un ingreso futuro o anterior al nacimiento SHALL responder 400 `VALIDATION_ERROR` con el campo.

#### Scenario: [Unit] Formato
- **WHEN** se valida cada dato mal escrito y un ingreso futuro
- **THEN** falla su campo

#### Scenario: [Int] Ingreso antes de nacer
- **WHEN** `joinedAt` es anterior al nacimiento
- **THEN** 400 y no queda ninguna fila

### Requirement: A self guardian needs a phone
Con `SELF`, sin celular guardado ni enviado, SHALL NOT registrarse: 400 en `player.phone` si la persona es nueva, 409 `GUARDIAN_PHONE_REQUIRED` si existe.

#### Scenario: [Unit] Celular mal escrito
- **WHEN** se valida `player.phone` mal escrito
- **THEN** falla ese campo

#### Scenario: [Int] Sin celular
- **WHEN** se registra con `SELF` sin celular una persona nueva y una existente
- **THEN** 400 y 409, sin cambios

### Requirement: A registered primary guardian needs a phone
Un acudiente registrado sin celular, por id o por documento, SHALL exigirlo (409 `GUARDIAN_PHONE_REQUIRED`) y guardarlo si se envía.

#### Scenario: [Int] Completar el celular
- **WHEN** se registra sin celular y después con él, por id y por documento
- **THEN** 409 sin cambios; luego 201 y el celular queda en sus datos

### Requirement: Registration only fills empty data
De una persona existente SHALL completarse solo lo vacío.

#### Scenario: [Int] No reemplaza
- **WHEN** se registra enviando celular y género distintos de los guardados
- **THEN** los guardados no cambian

### Requirement: Staff save positions only when registering
STAFF SHALL guardar las posiciones al registrar y SHALL NOT cambiarlas ni borrarlas después.

#### Scenario: [Int] STAFF y las posiciones
- **WHEN** STAFF registra con posiciones y después intenta cambiarlas por la API y borrarlas o modificarlas por SQL como `app_api`
- **THEN** se guardan al registrar; después 403 y nada cambia

## MODIFIED Requirements

### Requirement: Adults can be their own guardian
Con `SELF`, un jugador adulto SHALL quedar como una sola persona con ambos roles y con celular.

#### Scenario: [Int] Su propio acudiente
- **WHEN** un adulto con celular se registra con `SELF`
- **THEN** hay una persona, un jugador, un acudiente y un vínculo
