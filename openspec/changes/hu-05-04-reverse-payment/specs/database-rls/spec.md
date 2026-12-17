## ADDED Requirements

### Requirement: Only owners and admins reverse a payment in the database
La base SHALL dejar pasar un pago a REVERSED solo a OWNER y ADMIN, con fecha, autor y motivo, y SHALL impedir volverlo a CONFIRMED.

#### Scenario: [Int] Reversa en la base
- **WHEN** como `app_api` un STAFF pasa un pago a REVERSED, un ADMIN lo hace sin motivo, y un ADMIN devuelve uno revertido a CONFIRMED
- **THEN** los tres fallan
