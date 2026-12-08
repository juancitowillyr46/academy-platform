# Spec Delta

## MODIFIED Requirements

### Requirement: Owners and admins see members and pending invitations
La pantalla «Miembros» SHALL listar los miembros (iniciales, rol y «Deshabilitada» si aplica) y las invitaciones pendientes (rol y vencimiento); las filas SHALL no tener botones y SHALL mostrar «›» solo si tienen acciones.

#### Scenario: [M] Lista de miembros e invitaciones
- **WHEN** un owner o admin abre Miembros
- **THEN** ve los miembros y las invitaciones pendientes con «vence el 11/12/2026», y «›» solo en las filas con acciones

## ADDED Requirements

### Requirement: Empty invitation list
La sección de invitaciones pendientes sin elementos SHALL mostrar el bloque vacío con ícono y «No hay invitaciones pendientes».

#### Scenario: [M] Sin invitaciones
- **WHEN** un owner abre Miembros sin invitaciones pendientes
- **THEN** ve el bloque con su ícono y el mensaje
