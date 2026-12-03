## ADDED Requirements

### Requirement: Invited users accept their invitation
Un usuario con sesión y correo confirmado SHALL poder aceptar una invitación vigente dirigida a su correo. SHALL crearse una membresía ACTIVE con el rol de la invitación y marcarse `accepted_at`.

#### Scenario: [Int] Aceptar
- **WHEN** un invitado acepta una invitación STAFF y otro una OWNER
- **THEN** ambos reciben 200 con academia, nombre y rol, tienen membresía ACTIVE, la invitación queda aceptada y la academia aparece en su lista

### Requirement: Unusable invitations cannot be accepted
Un token vencido, revocado, usado o desconocido SHALL responder 410 `INVITATION_EXPIRED`, sin cambios.

#### Scenario: [Int] Token que no sirve
- **WHEN** se acepta con un token vencido, uno revocado, uno usado y uno desconocido
- **THEN** los cuatro responden 410 y no hay cambios

### Requirement: Invitations are accepted only with the invited email
Un usuario con otro correo SHALL recibir 403 `INVITATION_EMAIL_MISMATCH`, sin cambios.

#### Scenario: [Int] Otro correo
- **WHEN** un usuario acepta una invitación dirigida a otro correo
- **THEN** responde 403 y no hay membresía ni cambio en la invitación

### Requirement: Accepting keeps other memberships
Aceptar SHALL conservar las demás membresías del usuario.

#### Scenario: [Int] Ya pertenece a otra academia
- **WHEN** un miembro de B acepta una invitación de A
- **THEN** queda con las dos membresías y la de B no cambia

### Requirement: Unconfirmed emails cannot accept invitations
Un usuario sin correo confirmado SHALL recibir 403 `EMAIL_NOT_CONFIRMED`, sin cambios.

#### Scenario: [Int] Correo sin confirmar
- **WHEN** un usuario sin correo confirmado acepta su invitación
- **THEN** responde 403 y no hay cambios

### Requirement: Accepting does not change an existing membership
Si ya es miembro, SHALL responder 409 `ALREADY_MEMBER` (activo) o 409 `MEMBER_DISABLED` (deshabilitado), sin cambiar la membresía ni la invitación.

#### Scenario: [Int] Ya es miembro
- **WHEN** un miembro activo y uno deshabilitado aceptan una invitación de su academia
- **THEN** responden 409 con su código y no hay cambios

### Requirement: Suspended academies do not accept members
Si la academia está suspendida, SHALL responder 403 `TENANT_SUSPENDED` al dueño del correo, sin cambios. A otro correo SHALL responder `INVITATION_EMAIL_MISMATCH`.

#### Scenario: [Int] Academia suspendida
- **WHEN** el invitado y un usuario con otro correo aceptan una invitación de una academia suspendida
- **THEN** reciben 403 `TENANT_SUSPENDED` y 403 `INVITATION_EMAIL_MISMATCH`, sin cambios

### Requirement: Concurrent accepts create one membership
Dos aceptaciones simultáneas del mismo usuario SHALL crear una sola membresía.

#### Scenario: [Int] Aceptaciones simultáneas
- **WHEN** el invitado acepta dos veces a la vez
- **THEN** una responde 200, la otra 410, y hay una membresía

### Requirement: Accepting an invitation is audited
La aceptación SHALL quedar en `audit_logs` en la misma transacción, con el usuario como autor, y SHALL NOT mostrar el token ni el hash.

#### Scenario: [Int] Historial de la aceptación
- **WHEN** un invitado acepta
- **THEN** hay una fila CREATE de la membresía y una UPDATE de la invitación con su usuario, sin token ni hash

### Requirement: Accepting is limited to the session user and the invited academy
Aceptar SHALL afectar solo a la academia y la invitación del token, y solo al usuario de la sesión. Sin sesión SHALL responder 401. `anon` y `authenticated` SHALL NOT ejecutar la función.

#### Scenario: [Int] Aislamiento
- **WHEN** un invitado acepta una invitación de A, y también se intenta sin sesión por la API y por SQL como `anon`, `authenticated` y `app_api` sin usuario
- **THEN** las membresías de B y las demás invitaciones no cambian, sin sesión responde 401 y por SQL no se crea nada
