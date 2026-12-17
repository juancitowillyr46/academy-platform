# Spec Delta

## ADDED Requirements

### Requirement: Enrolling rejects another guardian's phone
Inscribir SHALL responder 409 `GUARDIAN_PHONE_ALREADY_EXISTS` en `guardian.phone` (`player.phone` con `SELF`) cuando quien queda como acudiente usa el celular de otro acudiente, sin decir de quién es, y SHALL NOT registrar nada.

#### Scenario: [Int] Inscribir con el celular de otro acudiente
- **WHEN** un staff inscribe un jugador con un acudiente nuevo, y a un adulto como su propio acudiente, con el celular de otro acudiente
- **THEN** las dos responden 409 `GUARDIAN_PHONE_ALREADY_EXISTS` en su campo y no queda ninguna fila

### Requirement: Linking rejects another guardian's phone
Agregar como acudiente a alguien que aún no lo es SHALL responder 409 `GUARDIAN_PHONE_ALREADY_EXISTS` en `phone` si su celular, enviado o guardado, es de otro acudiente, y nada SHALL cambiar.

#### Scenario: [Int] Vincular con el celular de otro acudiente
- **WHEN** se agrega un acudiente nuevo con el celular de otro, y un jugador adulto cuyo celular guardado es de otro
- **THEN** las dos responden 409 en `phone` y no se crea acudiente ni vínculo

### Requirement: A guardian's phone change is unique
Cambiar el celular de un acudiente por el de otro SHALL responder 409 `GUARDIAN_PHONE_ALREADY_EXISTS` en `phone`. Una corrección que no cambia el celular SHALL guardarse aunque ya esté repetido.

#### Scenario: [Int] Corregir el celular
- **WHEN** un admin cambia el celular de un acudiente por el de otro, y luego corrige el nombre de uno que ya lo tenía repetido
- **THEN** el primero responde 409 sin cambios y el segundo 200

### Requirement: Players may share a phone
Un jugador que no es acudiente SHALL poder tener el celular de un acudiente o de otro jugador.

#### Scenario: [Int] Jugadores con celular repetido
- **WHEN** se inscriben dos hermanos con la misma acudiente y el celular de ella, y se corrige el celular de un jugador por el de un acudiente
- **THEN** las tres operaciones terminan bien

### Requirement: Concurrent guardians do not share a phone
Dos registros simultáneos de acudientes distintos con el mismo celular SHALL terminar en un 201 y un 409 `GUARDIAN_PHONE_ALREADY_EXISTS`, nunca en 500.

#### Scenario: [Int] Dos registros a la vez
- **WHEN** se lanzan a la vez, 20 veces seguidas, dos registros con acudientes distintos y el mismo celular
- **THEN** cada vez uno responde 201, el otro 409, y queda un solo acudiente con ese número

### Requirement: Phone uniqueness is per academy
El celular de un acudiente de otra academia, o de un acudiente borrado, SHALL poder usarse.

#### Scenario: [Int] Otra academia y acudiente borrado
- **WHEN** la academia A registra un acudiente con el celular de uno de B, y con el de uno borrado de A
- **THEN** las dos responden 201 y B no cambia

### Requirement: A new guardian needs a phone
Al agregar un acudiente nuevo, el celular efectivo (guardado o enviado) SHALL ser obligatorio, reciba avisos o no; sin él SHALL responder 400 `VALIDATION_ERROR` en `phone`. El validador SHALL comprobar el formato cuando se envíe; el handler SHALL resolver la obligatoriedad dentro de la transacción.

#### Scenario: [Int] Acudiente nuevo sin celular
- **WHEN** un staff agrega una persona nueva sin celular, una existente con celular guardado y `phone: null`, y una existente sin celular
- **THEN** la persona con celular guardado se vincula sin reenviarlo; las otras dos responden 400 `VALIDATION_ERROR` en `phone` sin crear nada

### Requirement: A saved guardian without a phone cannot be linked
Vincular a un acudiente registrado sin celular, o activarle los avisos, SHALL responder 409 `GUARDIAN_PHONE_REQUIRED` y nada SHALL cambiar.

#### Scenario: [Int] Acudiente guardado sin celular
- **WHEN** un acudiente sin celular se vincula a otro jugador sin avisos, y un admin le activa los avisos en su vínculo actual
- **THEN** las dos responden 409 `GUARDIAN_PHONE_REQUIRED` y nada cambia

#### Scenario: [Int] Aislamiento del contacto
- **WHEN** un admin de A pide la ficha de un jugador de B y activa los avisos de un vínculo de B
- **THEN** recibe 404 y B no cambia

### Requirement: Guardian phone availability is private and tenant scoped
`GET /api/v1/tenants/{tenantId}/guardians/phone-in-use` SHALL admitir `phone` y `exceptPersonId` opcional y devolver solo `{ "inUse": bool }` a OWNER, ADMIN y STAFF. SHALL contar solo otros acudientes vigentes de la academia usando `PersonQueries`; jugadores, borrados, otra academia y la persona excluida no cuentan. VIEWER SHALL recibir 403, el celular inválido 400 `VALIDATION_ERROR`, y un recurso de B consultado con acceso solo a A SHALL responder 404.

#### Scenario: [Int] Consultar disponibilidad con permisos y aislamiento (criterio 11)
- **WHEN** owner, admin y staff consultan un celular de otro acudiente y después uno de jugador, borrado, otra academia o de `exceptPersonId`; VIEWER y una petición inválida hacen la misma consulta
- **THEN** solo el otro acudiente vigente responde `inUse: true`, no se revelan identidades, VIEWER recibe 403, el celular inválido 400 y A no obtiene información de B

### Requirement: Document lookup returns only the phone ending
`GET /people/by-document` SHALL devolver `phoneEnding` con los últimos cuatro dígitos, o `null` sin celular, en `exact` y `otherTypes`; SHALL NOT devolver la propiedad `phone` ni el número completo.

#### Scenario: [Int] Minimizar el celular por documento (criterio 12)
- **WHEN** se busca un documento con coincidencia exacta y personas bajo otros tipos, con celular y sin él
- **THEN** cada resultado contiene únicamente `phoneEnding` con cuatro dígitos o `null`, sin `phone` ni celulares completos

## REMOVED Requirements

### Requirement: A new guardian without notifications needs no phone
**Reason**: todo acudiente necesita celular.
**Migration**: «A new guardian needs a phone».

### Requirement: Notifications need the guardian's phone
**Reason**: el celular ya no depende de los avisos.
**Migration**: «A saved guardian without a phone cannot be linked».
