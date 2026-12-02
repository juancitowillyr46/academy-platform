# database-health Specification

## Purpose

Verificación de que la API alcanza su base de datos: `GET /health/db`.

## Requirements

### Requirement: Database health endpoint
`GET /health/db` SHALL responder `200` con `{ "status": "Healthy" }` cuando la base responde y `503` cuando no.

#### Scenario: [Int] La base está disponible
- **WHEN** se llama `GET /health/db` con la base disponible
- **THEN** responde 200 con `{ "status": "Healthy" }`

#### Scenario: [Int] La base no responde
- **WHEN** se llama `GET /health/db` con la base detenida
- **THEN** responde 503
