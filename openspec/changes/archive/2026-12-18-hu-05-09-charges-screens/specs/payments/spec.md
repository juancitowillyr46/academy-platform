## ADDED Requirements

### Requirement: The charges summary gives the academy date
`GET /charges/summary` SHALL incluir `today`, la fecha de hoy en la zona horaria de la academia.

#### Scenario: [Int] Hoy de la academia
- **WHEN** se pide el resumen cuando en la zona horaria de la academia es un día distinto al de UTC
- **THEN** `today` trae el día de la academia

### Requirement: Charges can be listed newest first
`GET /charges` con `newestFirst=true` SHALL ordenar del vencimiento más nuevo al más viejo, también entre páginas; sin él, SHALL mantener el orden del más viejo al más nuevo.

#### Scenario: [Int] Orden entre páginas
- **WHEN** se listan tres cobros con vencimientos distintos en páginas de dos, con `newestFirst=true` y sin él
- **THEN** la primera lista va del más nuevo al más viejo y la segunda al revés, sin repetir ni saltar cobros

### Requirement: A listed charge says who is responsible
Cada cobro de `GET /charges` SHALL traer `responsibleGuardianId`, el acudiente que responde por él.

#### Scenario: [Int] Responsable tras cambiar el principal
- **WHEN** cambia el acudiente principal de un jugador con cobros pendientes y se listan sus cobros
- **THEN** `responsibleGuardianId` sigue siendo el acudiente anterior
