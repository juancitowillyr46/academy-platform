# Spec Delta

## ADDED Requirements

### Requirement: Player profile has first and last names
La ficha (`GET /players/{playerId}`) SHALL traer `firstName` y `lastName` además de `fullName`, para todos los roles.

#### Scenario: [Int] Nombres separados en la ficha
- **WHEN** un owner y un viewer piden la ficha de «Juan Pérez»
- **THEN** ambos reciben `firstName` «Juan» y `lastName` «Pérez», y el resto de la ficha no cambia
