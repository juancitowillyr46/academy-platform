# Spec Delta

## ADDED Requirements

### Requirement: Guardian profile has the names apart
`GET /guardians/{guardianId}` SHALL devolver además `firstName` y `lastName`, para todos los roles.

#### Scenario: [Int] Nombres y apellidos en la ficha
- **WHEN** un miembro pide la ficha de «María Gómez»
- **THEN** responde 200 con `firstName` «María» y `lastName` «Gómez», y un viewer sigue sin documento, celular ni correo
