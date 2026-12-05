## ADDED Requirements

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
