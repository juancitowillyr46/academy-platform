# dev-seed Specification

## Purpose

Datos ficticios de desarrollo (`database/seed/seed_local.sql`) para trabajar y probar sin datos reales.

## Requirements

### Requirement: Development seed with fictitious data
`database/seed/seed_local.sql` SHALL cargar solo datos ficticios: la academia Los Pumas con su owner y un entrenador, un miembro deshabilitado, un usuario sin academia, un usuario en dos academias y un tenant suspendido.

#### Scenario: [V] El seed se carga
- **WHEN** se carga el seed sobre la base con la migración aplicada
- **THEN** existen Los Pumas con un miembro `OWNER` y uno `STAFF`, un miembro `DISABLED`, un usuario sin membresías, un usuario con dos membresías `ACTIVE` y un tenant `SUSPENDED`, y el script se puede ejecutar de nuevo sin error
