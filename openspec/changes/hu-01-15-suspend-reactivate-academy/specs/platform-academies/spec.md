## ADDED Requirements

### Requirement: The platform admin suspends an academy
`POST /api/v1/platform/tenants/{id}/suspend` `{ reason }` sobre una academia activa SHALL dejarla `SUSPENDED` con ese motivo y responder 200; desde la siguiente petición sus miembros SHALL recibir 403 `TENANT_SUSPENDED`, sus invitaciones SHALL no poder usarse y las demás academias SHALL no cambiar.

#### Scenario: [Int] Suspender corta el acceso solo a esa academia
- **WHEN** se suspende la academia A
- **THEN** un miembro de A recibe 403 en sus rutas y deja de verla en `me/tenants`, ver, aceptar y unirse con una invitación de A responden 403, y B funciona igual

### Requirement: The platform admin reactivates an academy
Reactivar una academia suspendida SHALL dejarla `ACTIVE`, sin motivo, y sus miembros SHALL volver a entrar con los mismos datos.

#### Scenario: [Int] Reactivar devuelve el acceso
- **WHEN** se reactiva la academia A
- **THEN** responde 200, el motivo queda vacío y el mismo miembro lee los mismos datos

### Requirement: The reason is validated and trimmed
El motivo SHALL guardarse sin espacios al inicio ni al final; vacío, solo espacios o de más de 500 caracteres SHALL responder 400 `VALIDATION_ERROR` en `reason`.

#### Scenario: [Unit] Motivo inválido
- **WHEN** el motivo es vacío, solo espacios o tiene 501 caracteres
- **THEN** la validación falla en `reason`; con 500 es válido

### Requirement: Invalid transitions change nothing
Una academia inexistente SHALL responder 404 `RESOURCE_NOT_FOUND`; suspender una suspendida, 409 `TENANT_ALREADY_SUSPENDED`; reactivar una activa, 409 `TENANT_NOT_SUSPENDED`.

#### Scenario: [Int] Estado ya cambiado
- **WHEN** se repite cada acción y se usa un id inexistente
- **THEN** 409 o 404, y no cambian el estado, el motivo ni el historial

### Requirement: Only platform admins change the status
Cualquier otro usuario, aunque sea owner de la academia, SHALL recibir 403 `INSUFFICIENT_ROLE` (401 sin sesión); tampoco SHALL poder hacerlo directamente en la base.

#### Scenario: [Int] Un owner no se reactiva solo
- **WHEN** el owner llama a las rutas, ejecuta las funciones con su sesión o hace `update` del estado, y `anon` o `authenticated` intentan ejecutarlas
- **THEN** 403, ningún cambio y permiso denegado

### Requirement: Status changes are audited without giving access
Cada cambio SHALL guardar en `audit_logs`, en la misma transacción, el estado y el motivo anteriores y nuevos con el administrador como autor; el administrador SHALL NOT obtener acceso a los datos de la academia, y ninguna ruta de academia SHALL devolver el motivo.

#### Scenario: [Int] Historial y sin acceso
- **WHEN** el administrador suspende y reactiva y después pide una ruta de la academia
- **THEN** hay dos filas `UPDATE` de `tenants` con `before` y `after`, y la ruta responde 404
