## ADDED Requirements

### Requirement: Members cannot create or change OWNER invitations
Ningún miembro de una academia SHALL poder crear una invitación OWNER, convertir otra en OWNER ni cambiar una existente.

#### Scenario: [Int] Invitación OWNER bloqueada para miembros
- **WHEN** un OWNER y un ADMIN intentan, como `app_api`, crear una invitación OWNER, convertir una STAFF en OWNER o cambiar una OWNER
- **THEN** la base lo rechaza o no afecta filas
