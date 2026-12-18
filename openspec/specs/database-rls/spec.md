# database-rls Specification

## Purpose

Defensa en profundidad en la base (barreras B1 y B5): RLS activo en todo `public`, políticas por operación con `is_member` / `has_role`, y sesión de base (usuario y academia) fijada y borrada por conexión.

## Requirements

### Requirement: Every public table has RLS enabled (B1)
Toda tabla de `public` SHALL tener RLS activo (`pg_tables.rowsecurity = true`). La *anon key* SHALL NOT leer filas por la API REST de Supabase.

#### Scenario: [Int] RLS activo en todas las tablas
- **WHEN** se consulta `pg_tables` para el esquema `public`
- **THEN** todas las tablas tienen `rowsecurity = true`

#### Scenario: [E2E] La anon key no lee nada
- **WHEN** se llama `GET /rest/v1/tenants` con la *anon key* pública
- **THEN** no devuelve filas (lista vacía o 401/403)

### Requirement: Policies isolate academies in the database (B5)
Las políticas SHALL permitir leer y escribir una fila de academia solo si el usuario de la sesión (`auth.uid()`) es miembro `ACTIVE` de esa academia y la fila pertenece a la academia de la ruta (`app.tenant_id`). Sin usuario o sin `app.tenant_id` en la sesión, las políticas SHALL devolver cero filas. `is_member` y `has_role` SHALL ser `security definer`, `stable`, `set search_path = ''` con referencias cualificadas.

#### Scenario: [Int] IgnoreQueryFilters no cruza academias
- **WHEN** un miembro de A, con la ruta de A, ejecuta una consulta con `IgnoreQueryFilters()` que busca filas de B
- **THEN** Postgres no devuelve filas de B
- **WHEN** una persona miembro de A y de B, con la ruta de A, intenta insertar, actualizar o borrar filas de B
- **THEN** la base lo rechaza o no afecta filas
- **WHEN** la sesión no tiene usuario o no tiene `app.tenant_id`
- **THEN** ninguna tabla devuelve filas

### Requirement: Role-restricted operations are enforced by policies
Las operaciones reservadas a OWNER o ADMIN SHALL estar protegidas por `has_role` en la política; un STAFF o VIEWER no SHALL modificarlas ni borrarlas.

#### Scenario: [Int] STAFF no borra lo reservado a OWNER o ADMIN
- **WHEN** un STAFF de la academia de la ruta intenta un `delete` reservado a OWNER o ADMIN
- **THEN** no se borra ninguna fila

### Requirement: Database session does not leak between requests
La API SHALL fijar `request.jwt.claims` y `app.tenant_id` al abrir cada conexión y SHALL borrarlos al devolverla al pool; dos peticiones seguidas sobre la misma conexión física no SHALL compartir usuario ni academia.

#### Scenario: [Int] Dos peticiones seguidas sobre el mismo pool
- **WHEN** el usuario U1 (academia A) y luego el usuario U2 (academia B) hacen peticiones sobre un pool de una sola conexión
- **THEN** cada petición ve solo su usuario y su academia, y una conexión recién tomada sin contexto no ve usuario ni academia

### Requirement: resolve_tenant_access uses the session user
`resolve_tenant_access(p_tenant_id)` SHALL tomar el usuario de `auth.uid()`; SHALL NOT aceptar el usuario como parámetro.

#### Scenario: [Int] Membresía del usuario de la sesión
- **WHEN** se llama la función con los claims de un usuario fijados en la sesión
- **THEN** devuelve la membresía de ese usuario; sin claims, devuelve el estado del tenant con `member_*` nulos

### Requirement: Members cannot create or change OWNER invitations
Ningún miembro de una academia SHALL poder crear una invitación OWNER, convertir otra en OWNER ni cambiar una existente.

#### Scenario: [Int] Invitación OWNER bloqueada para miembros
- **WHEN** un OWNER y un ADMIN intentan, como `app_api`, crear una invitación OWNER, convertir una STAFF en OWNER o cambiar una OWNER
- **THEN** la base lo rechaza o no afecta filas

### Requirement: Player positions are isolated by RLS
`player_positions` SHALL tener RLS: los miembros activos de la academia leen; OWNER y ADMIN insertan, cambian y borran. La academia A SHALL NOT leer ni escribir las posiciones de B. `app_api` SHALL tener `DELETE` solo en `guardian_links` y `player_positions`.

#### Scenario: [Int] RLS de las posiciones
- **WHEN** por SQL como `app_api`, un admin de A lee, inserta, cambia y borra posiciones de un jugador de B, y un staff de A intenta escribir las de un jugador de A
- **THEN** A ve cero filas de B y cambia cero filas, y al staff la base se lo impide

#### Scenario: [Int] Permisos de borrado
- **WHEN** se listan los permisos de `app_api` sobre las tablas de `public`
- **THEN** solo `guardian_links` y `player_positions` tienen `DELETE`

### Requirement: Payments are protected by RLS
`payments`, `payment_allocations` y `receipt_counters` SHALL tener RLS: leen y crean OWNER, ADMIN y STAFF de la academia; VIEWER no ve nada; nadie borra; un pago solo cambia para revertirse y un abono nunca cambia.

#### Scenario: [Int] Pagos en la base
- **WHEN** como `app_api`, un VIEWER lee pagos, un STAFF cambia el monto de un pago o de un abono, y alguien los borra
- **THEN** el VIEWER lee 0 filas y los cambios y borrados fallan

### Requirement: Staff updates charge status but cannot void
STAFF SHALL poder cambiar el estado de un cobro a PENDING, PARTIAL o PAID; la base SHALL impedirle dejarlo VOID.

#### Scenario: [Int] STAFF y cobros
- **WHEN** como `app_api` con rol STAFF se cambia un cobro a PARTIAL y otro a VOID
- **THEN** el primero cambia y el segundo falla

### Requirement: Only owners and admins reverse a payment in the database
La base SHALL dejar pasar un pago a REVERSED solo a OWNER y ADMIN, con fecha, autor y motivo, y SHALL impedir volverlo a CONFIRMED.

#### Scenario: [Int] Reversa en la base
- **WHEN** como `app_api` un STAFF pasa un pago a REVERSED, un ADMIN lo hace sin motivo, y un ADMIN devuelve uno revertido a CONFIRMED
- **THEN** los tres fallan

### Requirement: Receipt issuer data is readable by money handlers only
La función `receipt_issuer` SHALL devolver a OWNER, ADMIN y STAFF de la academia de la sesión, si tiene datos legales, solo el nombre visible, la razón social, el tipo y número de identificación con su dígito, la dirección, el municipio, el teléfono, el correo y el pie de recibo; a VIEWER o sin academia SHALL devolver nada.

#### Scenario: [Int] Emisor del recibo
- **WHEN** como `app_api` un STAFF, un VIEWER y una sesión de otra academia llaman la función
- **THEN** el STAFF recibe una fila con esos datos de su academia y los otros no reciben filas; `tenant_legal_profiles` sigue sin filas para STAFF
