# academy-details Specification

## Purpose

Leer los datos de la academia y dejar que solo su owner cambie el nombre, con el permiso en la API y en la base y el cambio registrado en el historial.

## Requirements

### Requirement: The owner renames the academy
El OWNER de la academia de la ruta SHALL poder cambiar su nombre con `PATCH /api/v1/tenants/{tenantId}` `{ name }`, que responde 200 `{ id, name }`; la lista de sus academias SHALL mostrar el nombre nuevo.

#### Scenario: [Int] El owner cambia el nombre
- **WHEN** un owner envía un nombre nuevo
- **THEN** responde 200 con `id` y `name`, y `GET /api/v1/me/tenants` trae el nombre nuevo como `name` y como `branding.displayName`, también si la academia tiene marca sin nombre visible

### Requirement: The name is validated and trimmed
El nombre SHALL quitar los espacios al inicio y al final; vacío, solo espacios o de más de 100 caracteres SHALL responder 400 `VALIDATION_ERROR` con el campo `name`.

#### Scenario: [Unit] Nombre inválido
- **WHEN** el nombre es vacío, solo espacios o tiene 101 caracteres
- **THEN** la validación falla en `name`; « Los Pumas » se guarda como «Los Pumas»

### Requirement: Only the owner renames, in the API and in the database
ADMIN, STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`; aunque el código lo intentara, la base SHALL no cambiar la fila si el usuario de la sesión no es OWNER de la academia de la ruta.

#### Scenario: [Int] Otro rol no cambia el nombre
- **WHEN** un admin, staff o viewer envía el cambio, y cuando se ejecuta un `update` directo con la sesión de un admin
- **THEN** la API responde 403 `INSUFFICIENT_ROLE` y el `update` no afecta ninguna fila

### Requirement: Academies are isolated
Un owner de otra academia SHALL recibir 404 y nada SHALL cambiar.

#### Scenario: [Int] La academia A no cambia ni lee la B
- **WHEN** el owner de A envía `PATCH` o `GET` a la ruta de B
- **THEN** responde 404 y el nombre de B no cambia

### Requirement: Suspended academies are not renamed
Una academia suspendida SHALL responder 403 `TENANT_SUSPENDED` y nada SHALL cambiar.

#### Scenario: [Int] Academia suspendida
- **WHEN** el owner de una academia suspendida cambia el nombre
- **THEN** responde 403 `TENANT_SUSPENDED` y el nombre no cambia

### Requirement: The API can only change the academy name
La base SHALL impedir que `app_api` cambie cualquier columna de `tenants` distinta de `name`, `updated_at` y `updated_by`.

#### Scenario: [Int] Otra columna no se puede cambiar
- **WHEN** con la sesión del owner se ejecuta un `update` de `slug`, `status`, `suspended_reason`, `business_type`, `timezone`, `currency` o `settings`
- **THEN** la base responde permiso denegado y la fila no cambia

### Requirement: Renaming is audited
Cada cambio de nombre SHALL quedar en `audit_logs` con la academia, su autor, el nombre anterior y el nuevo; guardar el mismo nombre SHALL responder 200 sin agregar historial.

#### Scenario: [Int] Historial del cambio
- **WHEN** un owner cambia el nombre y después envía el mismo nombre
- **THEN** hay una fila `UPDATE` de `tenants` con `tenant_id` = la academia, `user_id` = el owner y `before`/`after` del nombre, y la segunda vez responde 200 sin otra fila

### Requirement: Owners and admins read the academy
`GET /api/v1/tenants/{tenantId}` SHALL responder 200 `{ id, name, slug, timezone, currency }` al OWNER o ADMIN y 403 `INSUFFICIENT_ROLE` a STAFF o VIEWER.

#### Scenario: [Int] Consultar la academia
- **WHEN** un owner, admin, staff o viewer consulta la academia
- **THEN** el owner y el admin reciben los cinco datos, y el staff y el viewer 403 `INSUFFICIENT_ROLE`
