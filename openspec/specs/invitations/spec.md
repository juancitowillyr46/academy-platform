# invitations Specification

## Purpose

Invitar por correo a una persona para que se una a una academia, y ver las invitaciones pendientes.

## Requirements

### Requirement: Owners and admins invite members by email
Un OWNER o ADMIN SHALL poder invitar con un correo y el rol ADMIN, STAFF o VIEWER. La invitación SHALL vencer en 7 días y el correo SHALL llevar el enlace con el token. La base SHALL guardar solo el hash; el historial SHALL NOT mostrar el token ni el hash.

#### Scenario: [Int] Invitar a un STAFF
- **WHEN** un OWNER invita un correo con el rol STAFF
- **THEN** responde 201 con `Location`, hay una invitación a 7 días, se envía un correo cuyo token tiene el hash guardado, y `audit_logs` lo muestra como `[REDACTED]`

### Requirement: Only owners and admins manage invitations
Un STAFF o VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE` al invitar o ver invitaciones.

#### Scenario: [Int] Rol sin permiso
- **WHEN** un STAFF y un VIEWER invitan y piden la lista
- **THEN** responde 403 `INSUFFICIENT_ROLE`, no se crea nada y no se envía ningún correo

### Requirement: Members cannot invite owners
El rol OWNER en la petición SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Unit] Rol OWNER
- **WHEN** la petición lleva el rol OWNER
- **THEN** la validación la rechaza con un error en `role`

### Requirement: Existing members cannot be invited
Un correo de un miembro activo SHALL responder 409 `ALREADY_MEMBER`; el de uno deshabilitado, 409 `MEMBER_DISABLED`. No SHALL crearse la invitación ni enviarse el correo.

#### Scenario: [Int] Miembro activo o deshabilitado
- **WHEN** un OWNER invita el correo de un miembro activo y el de uno deshabilitado, también con mayúsculas
- **THEN** responde 409 `ALREADY_MEMBER` y 409 `MEMBER_DISABLED`, sin invitación ni correo

### Requirement: Inviting again renews the invitation
Con una invitación sin aceptar ni revocar, invitar otra vez SHALL renovar la misma fila (token, vencimiento y rol). SHALL existir como máximo una por correo y academia, sin contar las OWNER, que SHALL NOT cambiar.

#### Scenario: [Int] Renovación y simultáneas
- **WHEN** un OWNER invita dos veces el mismo correo, y otro correo con dos peticiones a la vez
- **THEN** todas responden 201, queda una sola invitación por correo y solo vale el hash más reciente; una invitación OWNER existente no cambia

### Requirement: Nothing is saved when the email fails
Si el correo no se puede enviar, SHALL responder 503 `EMAIL_NOT_SENT` sin guardar cambios.

#### Scenario: [Int] Fallo de envío
- **WHEN** el envío falla al crear y al renovar una invitación
- **THEN** responde 503 `EMAIL_NOT_SENT`, no hay fila nueva ni historial, y la renovada conserva su hash

### Requirement: Owners and admins list pending invitations
La lista SHALL ser paginada y mostrar solo invitaciones no aceptadas, no revocadas y no vencidas.

#### Scenario: [Int] Lista de pendientes
- **WHEN** un OWNER y un ADMIN piden la lista cuando hay pendientes, aceptadas, revocadas y vencidas
- **THEN** reciben 200 solo con las pendientes, sin token ni hash; otro `status` responde 400

### Requirement: Invitations are isolated between academies
Un miembro de la academia A SHALL NOT leer ni crear invitaciones de B, ni conocer sus miembros.

#### Scenario: [Int] A no lee ni escribe B
- **WHEN** un OWNER de A, que no es miembro de B, invita y pide la lista en la ruta de B, y en A invita el correo de un miembro de B
- **THEN** en B responde 404 y no cambia nada; en A responde 201, sin revelar que es miembro de B

### Requirement: Platform admins send the OWNER invitation
Un administrador de plataforma SHALL poder enviar la invitación OWNER sin aceptar de una academia. Cada envío SHALL usar un token nuevo, vencer en 7 días y anular el enlace anterior. La base SHALL guardar solo el hash.

#### Scenario: [Int] Enviar y reenviar
- **WHEN** el administrador envía la invitación dos veces, la segunda ya vencida
- **THEN** ambas responden 200 con id, correo y vencimiento a 7 días, salen dos correos con tokens distintos y solo vale el hash del último

### Requirement: Only platform admins send the OWNER invitation
Quien no es administrador de plataforma SHALL recibir 403 `INSUFFICIENT_ROLE`, o 401 sin sesión, sin cambios. `anon` y `authenticated` SHALL NOT ejecutar la función.

#### Scenario: [Int] Usuario sin permiso
- **WHEN** un OWNER de otra academia y una petición sin sesión llaman a la operación, y el primero también llama a la función como `app_api`
- **THEN** responde 403 y 401, la función no cambia nada y no sale ningún correo

### Requirement: OWNER invitations are sent only when possible
SHALL responder 404 `RESOURCE_NOT_FOUND` si la academia no existe, 403 `TENANT_SUSPENDED` si está suspendida y 409 `NO_PENDING_INVITATION` si no hay invitación OWNER pendiente, sin cambios ni correo.

#### Scenario: [Int] Nada que enviar
- **WHEN** el administrador la envía en una academia inexistente, una suspendida, una sin invitación, una aceptada y una revocada
- **THEN** responde 404, 403, 409, 409 y 409, sin cambios ni correos

### Requirement: A failed email does not renew the OWNER invitation
Si el correo no se puede enviar, SHALL responder 503 `EMAIL_NOT_SENT` sin guardar cambios ni historial.

#### Scenario: [Int] Fallo de envío
- **WHEN** el envío falla
- **THEN** responde 503 y la invitación y el historial quedan igual

### Requirement: Sending the OWNER invitation is audited
El envío SHALL quedar en `audit_logs` en la misma transacción, con el administrador como autor, y SHALL NOT mostrar el token ni el hash.

#### Scenario: [Int] Historial del envío
- **WHEN** el administrador envía la invitación
- **THEN** hay una fila UPDATE con su usuario, el vencimiento anterior y el nuevo, y `token_hash` como `[REDACTED]`

### Requirement: Sending the OWNER invitation gives no access
Enviar la invitación SHALL NOT dar al administrador acceso a la academia ni cambiar otras invitaciones.

#### Scenario: [Int] Aislamiento
- **WHEN** el administrador envía la invitación de A y después lee A por la API y por SQL como `app_api`
- **THEN** la API responde 404, SQL no devuelve filas, y las invitaciones de B y las no OWNER de A no cambian

### Requirement: Concurrent sends leave one valid link
Dos envíos simultáneos SHALL dejar una sola invitación y un solo enlace válido: el del último.

#### Scenario: [Int] Envíos simultáneos
- **WHEN** se envía dos veces a la vez
- **THEN** ambos responden 200, hay una invitación OWNER y su hash es el del último correo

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

### Requirement: A valid invitation can be previewed without a session
Sin sesión, un token vigente SHALL responder 200 con el nombre y el color de la academia, el rol, el correo de la invitación y si ese correo ya tiene cuenta, sin cambios.

#### Scenario: [Int] Vista previa
- **WHEN** se pide la vista previa de una invitación vigente, para un correo sin cuenta y para uno con cuenta
- **THEN** responde 200 con academia, color, rol y correo, `hasAccount` es false y true, y no hay cambios

### Requirement: Unusable invitations cannot be previewed or joined
Un token vencido, revocado, usado o desconocido SHALL responder 410 `INVITATION_EXPIRED` en la vista previa y al unirse, sin crear cuentas. Una academia suspendida SHALL responder 403 `TENANT_SUSPENDED`.

#### Scenario: [Int] Token que no sirve o academia suspendida
- **WHEN** se pide la vista previa y se une con un token vencido, uno revocado, uno usado, uno desconocido y uno de una academia suspendida
- **THEN** los cuatro primeros responden 410, el último 403, y el puerto de cuentas no recibe ninguna llamada

### Requirement: Invited users without an account can join
Con un token vigente, unirse SHALL crear la cuenta confirmada con el correo de la invitación (nunca uno de la petición), con el nombre y el celular, y responder 200 con el correo. La invitación SHALL seguir sin usar.

#### Scenario: [Int] Unirse
- **WHEN** se une con nombre, celular y contraseña
- **THEN** responde 200 con el correo de la invitación, el puerto de cuentas recibe ese correo, el nombre, el celular y la contraseña, y la invitación sigue sin aceptar

### Requirement: Joining with an existing account is rejected
Si el correo ya tiene cuenta, unirse SHALL responder 409 `ACCOUNT_EXISTS`, sin cambios.

#### Scenario: [Int] Cuenta que ya existe
- **WHEN** el puerto de cuentas informa que el correo ya tiene cuenta
- **THEN** responde 409 `ACCOUNT_EXISTS` y la invitación no cambia

### Requirement: Join input is validated
Una contraseña de menos de 8 caracteres, un nombre vacío o un celular sin formato internacional SHALL responder 400 `VALIDATION_ERROR` con el campo, sin crear la cuenta.

#### Scenario: [Int] Datos inválidos
- **WHEN** se une con una contraseña de 7 caracteres, con el nombre vacío y con el celular `3001112233`
- **THEN** cada uno responde 400 con su campo y el puerto de cuentas no recibe ninguna llamada

### Requirement: Accepting creates the profile of a joined account
Al aceptar, si el usuario no tiene perfil y su cuenta tiene nombre, SHALL crearse el perfil con ese nombre y el celular, en la misma transacción. Un perfil existente SHALL NOT cambiar.

#### Scenario: [Int] Perfil al aceptar
- **WHEN** acepta un usuario creado con nombre y celular, y otro que ya tiene perfil
- **THEN** el primero tiene perfil con su nombre y celular, y el perfil del segundo no cambia

### Requirement: Preview and join do not cross academies
La vista previa y unirse SHALL leer solo la invitación del token. `anon` y `authenticated` SHALL NOT ejecutar `preview_invitation`, y su resultado SHALL NOT incluir el token ni el hash.

#### Scenario: [Int] Aislamiento
- **WHEN** se pide la vista previa y se une con una invitación de la academia A, habiendo otra en B
- **THEN** la respuesta solo tiene datos de A, nada cambia en B, `anon` y `authenticated` no pueden ejecutar la función y su resultado no tiene token ni hash

### Requirement: Owners and admins revoke a pending invitation
El OWNER o ADMIN SHALL cancelar una invitación pendiente de su academia con `POST /api/v1/tenants/{tenantId}/invitations/{invitationId}/revoke`, que responde 200 `{ id, revokedAt }`; la invitación SHALL quedar con `revoked_at` y SHALL salir de la lista de pendientes. Nunca se borra.

#### Scenario: [Int] Cancelar una invitación pendiente
- **WHEN** un owner o admin cancela una invitación pendiente
- **THEN** responde 200 con `id` y `revokedAt`, la fila sigue con `revoked_at`, y `GET /invitations` ya no la trae

### Requirement: A revoked invitation cannot be accepted
Aceptar una invitación cancelada SHALL responder igual que una invitación que no existe, y no SHALL crear la membresía.

#### Scenario: [Int] Aceptar después de cancelar
- **WHEN** el invitado acepta con el enlace de una invitación cancelada
- **THEN** responde como una invitación inexistente (HU-01.04) y no hay membresía nueva

### Requirement: Only pending invitations are revoked
Una invitación aceptada o ya cancelada SHALL responder 409 `INVITATION_NOT_PENDING` y nada SHALL cambiar.

#### Scenario: [Int] Invitación aceptada o cancelada
- **WHEN** se cancela una invitación ya aceptada o ya cancelada
- **THEN** responde 409 `INVITATION_NOT_PENDING` y `revoked_at` no cambia

### Requirement: Only owners and admins of the academy revoke invitations
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`; una invitación de otra academia SHALL responder 404. La base SHALL no cambiar la fila aunque el código lo intente.

#### Scenario: [Int] Rol y aislamiento
- **WHEN** un staff o viewer cancela, el owner de A cancela una invitación de B, y se ejecuta un `update` directo con la sesión de un staff
- **THEN** responde 403 `INSUFFICIENT_ROLE`, luego 404, la invitación de B sigue pendiente, y el `update` no afecta ninguna fila

### Requirement: The same email can be invited again after revoking
Después de cancelar, invitar el mismo correo SHALL crear una invitación nueva.

#### Scenario: [Int] Invitar otra vez
- **WHEN** se cancela una invitación y se invita de nuevo el mismo correo
- **THEN** responde 201 y hay una invitación pendiente nueva, distinta de la cancelada

### Requirement: Revoking is audited
La cancelación SHALL quedar en `audit_logs` con su autor.

#### Scenario: [Int] Historial de la cancelación
- **WHEN** un admin cancela una invitación
- **THEN** hay una fila `UPDATE` de `tenant_invitations` con `user_id` = el admin y `revoked_at` en `after`

### Requirement: The OWNER invitation is revoked only by the platform
La invitación de rol OWNER (HU-01.09) SHALL responder 403 `INSUFFICIENT_ROLE` a un owner o admin y nada SHALL cambiar; la base SHALL no cambiar la fila aunque el código lo intente.

#### Scenario: [Int] Cancelar la invitación del dueño(a)
- **WHEN** un owner o admin cancela la invitación OWNER, y se ejecuta un `update` directo con la sesión del owner
- **THEN** responde 403 `INSUFFICIENT_ROLE`, la invitación sigue pendiente y el `update` no afecta ninguna fila
