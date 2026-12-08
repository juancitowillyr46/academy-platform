# Spec Delta

## ADDED Requirements

### Requirement: Migrant documents are accepted
El tipo de documento SHALL aceptar `CC`, `TI`, `RC`, `CE`, `PA`, `PPT`, `PEP` y `FOREIGN_ID` al registrar, vincular y corregir; otro valor SHALL responder 400 `VALIDATION_ERROR` con el campo. La regla de un documento por persona SHALL seguir por tipo y número.

#### Scenario: [Unit] Tipos de documento
- **WHEN** se valida cada uno de los 8 tipos y un valor fuera de la lista
- **THEN** los 8 son válidos y el otro falla en el tipo de documento

#### Scenario: [Int] Registrar y corregir con PPT
- **WHEN** un admin registra un jugador con `PPT`, corrige a un acudiente a `FOREIGN_ID` y envía `XX`
- **THEN** los dos primeros se guardan con ese tipo y el tercero responde 400 `VALIDATION_ERROR` en el tipo de documento

### Requirement: Player profile has the player's contact
La ficha (`GET /players/{playerId}`) SHALL traer el `phone` y el `email` del jugador; para VIEWER, SHALL llegar en `null`.

#### Scenario: [Int] Contacto en la ficha
- **WHEN** un staff y un viewer piden la ficha de un jugador con celular y correo
- **THEN** el staff recibe los dos y el viewer los recibe en `null`

### Requirement: A new guardian without notifications needs no phone
Al vincular un acudiente nuevo, el celular SHALL ser obligatorio solo si `receivesNotifications` no es `false`; sin celular y con avisos SHALL responder 400 `VALIDATION_ERROR` en `phone`.

#### Scenario: [Int] Acudiente sin celular
- **WHEN** un staff vincula un acudiente nuevo sin celular con `receivesNotifications: false`, y otro sin celular y sin enviar el campo
- **THEN** el primero responde 201 y el segundo 400 `VALIDATION_ERROR` en `phone`, sin crear nada

### Requirement: Notifications need the guardian's phone
Vincular recibiendo avisos a un acudiente ya registrado sin celular, o activarle los avisos, SHALL responder 409 `GUARDIAN_PHONE_REQUIRED` y nada SHALL cambiar.

#### Scenario: [Int] Avisos sin celular
- **WHEN** un acudiente registrado sin celular se vincula a otro jugador por su id con avisos, y un admin le activa los avisos en su vínculo actual
- **THEN** las dos responden 409 `GUARDIAN_PHONE_REQUIRED`, no se crea el vínculo y los avisos siguen apagados

#### Scenario: [Int] Aislamiento del contacto
- **WHEN** un admin de A pide la ficha de un jugador de B y activa los avisos de un vínculo de B
- **THEN** recibe 404 y B no cambia
