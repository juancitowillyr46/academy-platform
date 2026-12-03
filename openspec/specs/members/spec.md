# members Specification

## Purpose
Ver los miembros de una academia y quitar o devolver su acceso.
TBD - created by archiving change hu-01-05-disable-or-reactivate-member. Update Purpose after archive.

## Requirements

### Requirement: Owners disable members
Un OWNER SHALL poder cambiar un miembro a DISABLED. Ese miembro SHALL recibir 404 al entrar a la academia y su cuenta de Auth SHALL NOT cambiar.

#### Scenario: [Int] Deshabilitar
- **WHEN** un owner deshabilita a un STAFF
- **THEN** responde 200, el STAFF recibe 404 en la academia y su fila de Auth queda igual

### Requirement: An academy keeps an active owner
Deshabilitar al único OWNER activo SHALL responder 409 `LAST_OWNER` sin cambios, y la base SHALL impedirlo. Con otro OWNER activo SHALL permitirse.

#### Scenario: [Int] Último owner
- **WHEN** el único owner se deshabilita por la API y por SQL, y después lo hace un owner cuando hay otro
- **THEN** responde 409, SQL falla sin cambios, y con otro owner responde 200

### Requirement: Membership changes are audited
El cambio de estado SHALL quedar en `audit_logs` con su autor. Pedir el mismo estado SHALL responder 200 sin cambios ni historial.

#### Scenario: [Int] Historial
- **WHEN** un owner deshabilita a un miembro y repite la petición
- **THEN** ambas responden 200 y hay una sola fila UPDATE con el estado anterior y el nuevo

### Requirement: Owners and admins list members
OWNER y ADMIN SHALL ver la lista paginada de miembros, activos y deshabilitados, con nombre y correo. STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`.

#### Scenario: [Int] Lista de miembros
- **WHEN** un OWNER, un ADMIN, un STAFF y un VIEWER piden la lista
- **THEN** los dos primeros reciben la página con sus datos y los otros 403

### Requirement: Only owners change membership status
ADMIN, STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE` al cambiar un estado, y la base SHALL impedirlo.

#### Scenario: [Int] Sin permiso para cambiar
- **WHEN** un ADMIN, un STAFF y un VIEWER cambian un estado por la API y por SQL como `app_api`
- **THEN** responde 403 y SQL cambia cero filas

### Requirement: Owners reactivate members
Reactivar a un miembro SHALL devolverle el acceso con su mismo rol.

#### Scenario: [Int] Reactivar
- **WHEN** un owner reactiva a un STAFF deshabilitado
- **THEN** responde 200 y el STAFF vuelve a entrar como STAFF

### Requirement: Members are isolated between academies
Nadie SHALL ver ni cambiar miembros de otra academia: 404. La función de nombres y correos SHALL responder solo sobre la academia de la sesión a su OWNER o ADMIN, y `anon` y `authenticated` SHALL NOT ejecutarla.

#### Scenario: [Int] Aislamiento
- **WHEN** un owner de A lista B, cambia un miembro de B desde A y desde B, y pide a la función los usuarios de B
- **THEN** recibe 404 en la API, cero filas en la función y B no cambia

### Requirement: Concurrent changes keep an active owner
Dos owners que se deshabilitan a la vez SHALL dejar un OWNER activo.

#### Scenario: [Int] Cambios simultáneos
- **WHEN** dos owners se deshabilitan el uno al otro a la vez
- **THEN** uno responde 200, el otro 409 `LAST_OWNER`, y queda un owner activo

### Requirement: A membership keeps its user and academy
La base SHALL impedir cambiar `user_id` y `tenant_id` de una membresía.

#### Scenario: [Int] Identidad de la membresía
- **WHEN** un owner cambia por SQL el `user_id` o el `tenant_id` de una membresía
- **THEN** la base lo rechaza

### Requirement: The membership status is validated
Un estado desconocido o ausente SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Int] Estado inválido
- **WHEN** un owner envía un estado desconocido y otro vacío
- **THEN** ambos responden 400 sin cambios

### Requirement: Members without a profile are listed
Un miembro sin `profiles` SHALL aparecer en la lista con `fullName` en null.

#### Scenario: [Int] Miembro sin perfil
- **WHEN** se lista una academia con un miembro sin perfil
- **THEN** aparece con su correo y `fullName` en null
