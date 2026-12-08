# Spec Delta

## ADDED Requirements

### Requirement: Owners and admins set the player's positions
Con `PATCH /players/{playerId}`, OWNER y ADMIN SHALL guardar `primaryPosition` y `otherPositions` (`GOALKEEPER`, `DEFENDER`, `MIDFIELDER`, `FORWARD`) reemplazando las anteriores; `primaryPosition` en `null` con `otherPositions` vacío SHALL quitarlas todas. Las dos SHALL enviarse juntas.

#### Scenario: [Int] Guardar y reemplazar posiciones
- **WHEN** un admin envía principal `MIDFIELDER` y otras `[FORWARD]`, luego principal `DEFENDER` sin otras, y luego principal `null` con otras vacías
- **THEN** cada respuesta es 200 y quedan, en orden, volante con delantero, solo defensa, y ninguna posición

### Requirement: Positions are validated
Una posición repetida, la principal también entre las otras, otras posiciones sin principal, un valor fuera de la lista o enviar solo una de las dos SHALL responder 400 `VALIDATION_ERROR` en el campo, y nada SHALL cambiar.

#### Scenario: [Unit] Reglas de las posiciones
- **WHEN** se valida una repetida, la principal entre las otras, otras sin principal, un valor fuera de la lista y solo `otherPositions`
- **THEN** cada caso es inválido en su campo

#### Scenario: [Int] Posiciones inválidas
- **WHEN** un owner envía esos casos por la API a un jugador con posiciones
- **THEN** responde 400 `VALIDATION_ERROR` y las posiciones siguen iguales

### Requirement: Owners and admins set the dominant foot
`dominantFoot` (`RIGHT`, `LEFT` o `BOTH`) SHALL guardarse cuando se envía; otro valor SHALL responder 400 `VALIDATION_ERROR`; lo que no se envía SHALL NOT cambiar.

#### Scenario: [Int] Pie dominante
- **WHEN** un admin envía `LEFT`, luego solo posiciones y luego `HAND`
- **THEN** el pie queda `LEFT` después de las dos primeras y la tercera responde 400

### Requirement: Player profile has positions and foot
La ficha SHALL traer `dominantFoot`, `primaryPosition` y `otherPositions` (en el orden de la lista) para todos los roles.

#### Scenario: [Int] Posiciones en la ficha
- **WHEN** un viewer pide la ficha de un jugador volante, también delantero y defensa, zurdo
- **THEN** recibe `primaryPosition` `MIDFIELDER`, `otherPositions` `[DEFENDER, FORWARD]` y `dominantFoot` `LEFT`

### Requirement: Only owners and admins change positions and foot
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`; un jugador de otra academia SHALL responder 404; en los dos casos nada SHALL cambiar.

#### Scenario: [Int] Sin permiso y otra academia
- **WHEN** un staff y un viewer envían posiciones y pie, y un admin de A los envía a un jugador de B por la ruta de A y por la de B
- **THEN** los primeros reciben 403, el admin recibe 404 y ningún jugador cambia
