# Spec Delta

## ADDED Requirements

### Requirement: Player search shows age and data consent
La búsqueda SHALL traer en cada jugador `age` (años cumplidos hoy en la zona horaria de la academia) y `hasActiveConsent` (autorización GENERAL sin revocar, solo de esa academia), y el filtro `withoutConsent=true` SHALL devolver solo a quienes no la tienen. Para VIEWER, `hasActiveConsent` SHALL ser `null` y el filtro SHALL responder 403 `INSUFFICIENT_ROLE`. La ficha SHALL traer `age`.

#### Scenario: [Int] Edad, autorización y filtro sin autorización
- **WHEN** la academia A tiene un jugador con autorización GENERAL vigente, uno con autorización revocada, uno con solo autorización HEALTH y uno sin autorización, y la academia B tiene una autorización GENERAL sobre una persona con el mismo documento; se busca con `status=ACTIVE&withoutConsent=true` como STAFF y como VIEWER, y se pide la ficha
- **THEN** para STAFF el primero trae `hasActiveConsent: true`, los otros tres `false`, el filtro devuelve esos tres y `totalCount` 3, y la autorización de B no cuenta; `age` es la edad cumplida hoy en la zona horaria de la academia, también en la ficha; para VIEWER `hasActiveConsent` es `null` y el filtro responde 403 `INSUFFICIENT_ROLE`
