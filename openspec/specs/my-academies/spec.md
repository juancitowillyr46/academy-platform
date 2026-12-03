# my-academies Specification

## Purpose

Lista de las academias a las que pertenece el usuario de la sesión, sin mostrar las de otros.

## Requirements

### Requirement: A user lists their academies with their role
Un usuario con sesión SHALL recibir todas las academias ACTIVE donde su membresía está ACTIVE, con su rol en cada una.

#### Scenario: [Int] Usuario en dos academias
- **WHEN** un usuario ADMIN en una academia y OWNER en otra consulta
- **THEN** responde 200 con las dos y el rol de cada una

### Requirement: Disabled memberships and suspended academies are hidden
Una academia SHALL NOT aparecer si la membresía está DISABLED o si la academia está SUSPENDED.

#### Scenario: [Int] Membresía deshabilitada o academia suspendida
- **WHEN** consultan un miembro DISABLED y el OWNER de una academia SUSPENDED
- **THEN** esa academia no aparece en su lista

### Requirement: A user without memberships gets an empty list
Un usuario sin membresías SHALL recibir 200 con una lista vacía.

#### Scenario: [Int] Usuario sin membresías
- **WHEN** consulta un usuario con sesión y sin membresías
- **THEN** responde 200 con `[]`

### Requirement: Academies without branding are listed by their name
Una academia sin marca SHALL aparecer con su nombre como `displayName` y con `primaryColor` y `logoUrl` en `null`. La lista SHALL ir ordenada por `displayName`.

#### Scenario: [Int] Academia sin marca y orden
- **WHEN** consulta un miembro de una academia sin marca y de otra con marca
- **THEN** recibe las dos, ordenadas por `displayName`, y la que no tiene marca usa su nombre y `null`

### Requirement: The list never shows other users' academies
La lista SHALL contener solo las academias del usuario de la sesión. Sin sesión SHALL responder 401 `UNAUTHENTICATED`. En la base, `anon`, `authenticated` y `service_role` SHALL NOT poder ejecutar la función.

#### Scenario: [Int] Aislamiento entre usuarios
- **WHEN** consultan dos usuarios de academias distintas, una petición sin token y, en la base, `app_api` sin usuario y los roles `anon`, `authenticated` y `service_role`
- **THEN** cada usuario recibe solo las suyas, la petición sin token recibe 401, `app_api` sin usuario no recibe filas y los otros roles no pueden ejecutar la función
