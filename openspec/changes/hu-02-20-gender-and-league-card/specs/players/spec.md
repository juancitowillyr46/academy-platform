# Spec Delta

## ADDED Requirements

### Requirement: Owners and admins record the gender
`PATCH /people/{personId}` SHALL aceptar `gender` (`FEMALE`, `MALE` o `UNDISCLOSED`) y guardarlo; otro valor SHALL responder 400 `VALIDATION_ERROR` sin nombrar el campo; si no se envía, SHALL NOT cambiar.

#### Scenario: [Int] Guardar el género
- **WHEN** un admin envía `FEMALE`, luego solo el apellido y luego `OTHER`
- **THEN** el género queda `FEMALE` después de las dos primeras y la tercera responde 400 `VALIDATION_ERROR`

### Requirement: Owners and admins record the league card
`PATCH /players/{playerId}` SHALL aceptar `leagueCardNumber` de 1 a 20 letras o números sin espacios y guardarlo en mayúsculas; mal escrito SHALL responder 400 `VALIDATION_ERROR` en `leagueCardNumber`. Es opcional y SHALL poder repetirse entre jugadores.

#### Scenario: [Int] Guardar el carné
- **WHEN** un owner envía `ab123` a dos jugadores, luego `AB 12` y uno de 21 caracteres
- **THEN** los dos quedan con `AB123` y los otros responden 400 en `leagueCardNumber`

### Requirement: Player profile has gender and league card
La ficha SHALL traer `gender` y `leagueCardNumber`; para VIEWER, los dos SHALL llegar en `null`.

#### Scenario: [Int] Género y carné en la ficha
- **WHEN** un staff y un viewer piden la ficha de una jugadora con género y carné
- **THEN** el staff recibe los dos y el viewer los recibe en `null`

### Requirement: Gender and league card are isolated between academies
Enviar el género o el carné a una persona o un jugador de otra academia SHALL responder 404, y nada SHALL cambiar.

#### Scenario: [Int] Aislamiento del género y el carné
- **WHEN** un admin de A envía el género a una persona de B y el carné a un jugador de B, por la ruta de A y por la de B
- **THEN** recibe 404 y B no cambia
