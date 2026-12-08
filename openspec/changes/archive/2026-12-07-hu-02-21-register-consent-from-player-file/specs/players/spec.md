# Spec Delta

## ADDED Requirements

### Requirement: Player profile shows the data consent
La ficha (`GET /players/{playerId}`) SHALL traer `hasActiveConsent`: `true` si el jugador tiene una autorización GENERAL sin revocar en esa academia y `false` si no; para VIEWER SHALL llegar en `null`.

#### Scenario: [Int] Autorización en la ficha
- **WHEN** un staff pide la ficha de un jugador con autorización GENERAL vigente, de uno con la autorización revocada y de uno con solo HEALTH, y un viewer pide la primera
- **THEN** el staff recibe `true`, `false` y `false`, y el viewer recibe `null`

#### Scenario: [Int] La autorización de otra academia no cuenta
- **WHEN** la academia B tiene una autorización GENERAL de una persona con el mismo documento que un jugador de A, y un admin de A pide su ficha
- **THEN** recibe `hasActiveConsent: false`
