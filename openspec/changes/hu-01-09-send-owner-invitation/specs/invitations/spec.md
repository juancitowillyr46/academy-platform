## ADDED Requirements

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
