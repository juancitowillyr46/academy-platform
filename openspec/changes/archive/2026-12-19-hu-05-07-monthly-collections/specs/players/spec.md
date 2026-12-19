## ADDED Requirements

### Requirement: The players summary counts active players
`GET /players/summary` SHALL dar cuántos jugadores activos hay (`active`), cuántos de ellos ingresaron en el mes en curso de la academia (`joinedThisMonth`), cuántos tienen al menos un cobro vencido (`overdue`) y cuántos no (`upToDate`), también si no tienen cobros.

#### Scenario: [Int] Al día, vencidos y nuevos
- **WHEN** hay 4 activos (uno con dos cobros vencidos, uno con un cobro que vence hoy, uno con su cobro vencido anulado y uno sin cobros que ingresó hoy) y un inactivo con un cobro vencido
- **THEN** `active` es 4, `overdue` 1, `upToDate` 3, y el inactivo no cuenta en ninguno

#### Scenario: [Int] Ingreso de otro mes
- **WHEN** un activo ingresó el último día del mes pasado y otro el primer día de este mes
- **THEN** `joinedThisMonth` cuenta solo al segundo

### Requirement: Viewers do not learn who owes
Para VIEWER, `upToDate` y `overdue` SHALL ser `null`, nunca 0.

#### Scenario: [Int] VIEWER
- **WHEN** un VIEWER y un STAFF piden el resumen de una academia con un jugador vencido
- **THEN** los dos ven `active` y `joinedThisMonth`; STAFF ve `overdue` 1 y VIEWER recibe `null` en los otros dos

### Requirement: The players summary is isolated by academy
El resumen SHALL contar solo a los jugadores de la academia de la ruta y responder 404 a quien no es miembro.

#### Scenario: [Int] Aislamiento del resumen
- **WHEN** un miembro de A pide el resumen de A y el de B, y B tiene jugadores vencidos
- **THEN** el de A no los cuenta y el de B responde 404
