# audit-soft-delete Specification

## Purpose

Auditoría automática (columnas `created_*`/`updated_*` y `audit_logs` escrito por el interceptor de `SaveChanges`) y borrado lógico uniforme (filtro `SoftDelete`, `Remove()` → `deleted_at`/`deleted_by`), con la barrera de la base: `app_api` sin `DELETE`.

## Requirements

### Requirement: Audit columns are filled automatically
Al crear o modificar una entidad auditable, `created_at`, `created_by`, `updated_at` y `updated_by` SHALL quedar con la hora y el usuario de la petición sin que el código de la funcionalidad los asigne; sin usuario (worker) los campos `*_by` SHALL quedar vacíos.

#### Scenario: [Int] Columnas de auditoría de un alta y un cambio
- **WHEN** un usuario crea y luego modifica un registro
- **THEN** `created_by` y `updated_by` son su usuario, y `created_at` y `updated_at` tienen la hora de cada operación

### Requirement: audit_logs records every change of tenant tables
Cada alta, cambio y borrado de una tabla del tenant SHALL registrar en `audit_logs` la acción, la tabla, el id y los campos antes y después, en la misma transacción; cuando actúa el worker `actor_type` SHALL ser `SYSTEM`. `audit_logs` SHALL ser inmutable y solo legible por OWNER y ADMIN de su academia.

#### Scenario: [Int] Historial de alta, cambio y borrado
- **WHEN** se crea, modifica y borra un registro de una academia, como usuario y como worker
- **THEN** `audit_logs` tiene una fila por acción con tabla, id y antes/después, y `actor_type = SYSTEM` cuando actuó el worker

#### Scenario: [Int] Aislamiento de audit_logs entre academias
- **WHEN** un miembro de la academia A lee o escribe `audit_logs`
- **THEN** solo ve y crea filas de A; las de B no aparecen y un insert con el `tenant_id` de B es rechazado

### Requirement: Remove becomes a soft delete
Un `Remove()` sobre una entidad con borrado lógico SHALL guardar `deleted_at` y `deleted_by`, conservar la fila y ocultarla de listas y de la búsqueda por id (404).

#### Scenario: [Int] Borrado lógico
- **WHEN** se hace `Remove()` de una entidad con borrado lógico
- **THEN** la fila sigue en la base con `deleted_at` y `deleted_by`, y no aparece en listas ni por id (404)

### Requirement: SoftDelete filter is independent of Tenant
Apagar solo el filtro `SoftDelete` SHALL mostrar los borrados de la academia de la petición y nunca los de otra.

#### Scenario: [Int] IgnoreQueryFilters solo de SoftDelete
- **WHEN** una consulta de la academia A apaga solo `SoftDelete`
- **THEN** ve los borrados de A y ninguno de B

### Requirement: Physical DELETE is rejected by the database
`app_api` SHALL NOT poder ejecutar `DELETE` sobre tablas con borrado lógico, financieras ni legales. La única tabla donde SHALL poder borrar es `guardian_links`, una relación pura.

#### Scenario: [Int] DELETE físico rechazado
- **WHEN** `app_api` ejecuta un `DELETE` sobre una de esas tablas, y se revisan sus permisos en todas las tablas
- **THEN** Postgres lo rechaza por falta de privilegio, y `guardian_links` es la única con `DELETE`

### Requirement: Only the audit interceptor writes audit_logs
En `src/`, solo el interceptor de auditoría SHALL crear filas de `AuditLog`. Fuera de `src/`, las únicas excepciones SHALL ser las funciones de la base que crean una academia, que renuevan su invitación OWNER y que aceptan una invitación, porque su autor todavía no es miembro de ella.

#### Scenario: [Arq] Nadie escribe audit_logs fuera del interceptor
- **WHEN** se revisa el código de `src/`
- **THEN** ningún archivo distinto del interceptor de auditoría crea `AuditLog` ni lo añade a un `DbSet`

### Requirement: Sensitive columns are redacted in the audit
Una columna marcada como sensible (hashes, referencias a credenciales) SHALL constar en el antes/después de `audit_logs` por su nombre con el valor `[REDACTED]`, nunca con su valor real; un cambio que solo toca columnas sensibles SHALL escribir igualmente la fila.

#### Scenario: [Int] Columna sensible redactada
- **WHEN** se crea o modifica un registro con una columna sensible, sola o junto a columnas normales
- **THEN** `audit_logs` guarda las columnas normales con su valor y la sensible como `[REDACTED]`, y el valor real no aparece en ninguna fila

### Requirement: A academy cannot modify or delete another academy's rows by id
Un miembro de la academia A SHALL NOT poder modificar ni borrar por id un registro de B, ni por la ruta de A ni por la de B.

#### Scenario: [Int] PUT y DELETE de un registro de B
- **WHEN** un miembro de A hace PUT o DELETE sobre un registro de B por la ruta de A y por la de B
- **THEN** recibe 404 y la fila de B queda intacta, sin `deleted_at`

### Requirement: No bulk operations or raw SQL outside the audit path
En `src/` SHALL NOT usarse `ExecuteUpdate`, `ExecuteDelete`, `ExecuteSql*`, `FromSql*` ni `SqlQuery*`, porque se saltan el interceptor de auditoría. Las únicas excepciones SHALL ser archivos justificados por ruta relativa completa: `TenantRouteFilter`, los handlers cuyo SQL solo lee (listar academias propias, invitar y listar miembros) y los que llaman a una función que audita el cambio (crear academia, enviar la invitación OWNER y aceptar una invitación).

#### Scenario: [Arq] Sin operaciones masivas ni SQL directo
- **WHEN** se revisa el código de `src/`
- **THEN** ningún archivo fuera de la lista de excepciones los usa

#### Scenario: [Arq] Sin acceso ADO.NET directo
- **WHEN** se revisa el código de `src/`
- **THEN** `CreateCommand`, `GetDbConnection`, `NpgsqlCommand`, `NpgsqlConnection`, `NpgsqlDataSource` y `ExecuteNonQuery/Scalar/Reader` solo aparecen en `RlsSessionInterceptor` y `TenantRouteFilter`

### Requirement: Core entities with tenant_id are tenant entities
Toda entidad del modelo con propiedad `TenantId` SHALL ser entidad de academia (filtro `Tenant`, `TenantId` asignado y protegido por el interceptor), incluidas `TenantMember`, `TenantInvitation`, `TenantLegalProfile` y `TenantBranding`, y sus altas y cambios SHALL generar `audit_logs`, también donde `TenantId` es la clave.

#### Scenario: [Int] Entidades del núcleo de academia
- **WHEN** se recorre el modelo y se opera con las cuatro entidades en el contexto de A
- **THEN** toda entidad con `TenantId` es de academia, no se ve ninguna fila de B y cada alta y cambio queda en `audit_logs` con su academia

### Requirement: Non-members cannot read an academy's audit_logs
Quien no es miembro de una academia SHALL NOT leer su `audit_logs`, ni por la API (404) ni en una sesión SQL como `app_api` (cero filas).

#### Scenario: [Int] No miembro no lee audit_logs
- **WHEN** un usuario sin membresía en la academia A consulta su `audit_logs` por la API y por SQL como `app_api`
- **THEN** recibe 404 y cero filas

### Requirement: audit_logs is immutable in two layers
`app_api` SHALL NOT tener privilegio `UPDATE`, `DELETE` ni `TRUNCATE` sobre `audit_logs` con los permisos finales (migraciones y `database/roles/app_api.sql`), y EF SHALL lanzar `InvalidOperationException` si una fila `AuditLog` queda `Modified` o `Deleted`, también en `SaveChanges` síncrono.

#### Scenario: [Int] Historial inmutable
- **WHEN** `app_api` ejecuta `UPDATE` o `DELETE` sobre `audit_logs`, o EF intenta guardar un `AuditLog` modificado o borrado
- **THEN** Postgres responde 42501 y EF lanza `InvalidOperationException`

### Requirement: A forged Remove cannot reach another academy's row
Un `Remove()` armado a mano con el id de B y el `TenantId` de A, desde la ruta de A, SHALL fallar sin tocar la fila de B ni escribir filas en `audit_logs`.

#### Scenario: [Int] Remove forjado
- **WHEN** se hace `Remove(new X { Id = idDeB, TenantId = A })` desde la ruta de A
- **THEN** `SaveChanges` falla, B queda sin `deleted_at` y `audit_logs` no recibe filas

### Requirement: The TenantId key cannot change
Cambiar el `TenantId` de una entidad donde es la clave (`TenantBranding`, `TenantLegalProfile`) SHALL ser rechazado por EF o por el interceptor y por la base como `app_api`, y la fila no cambia.

#### Scenario: [Int] Cambio de clave TenantId
- **WHEN** se intenta cambiar el `TenantId` de esas entidades, por EF y por SQL como `app_api`
- **THEN** ambos lo rechazan y la fila queda igual

### Requirement: The audit interceptor is exempt only from the TenantId assignment rule
En la regla `[Arq]` de aislamiento, `AuditSaveChangesInterceptor` SHALL quedar exento solo de la regla de asignar `TenantId`; `IgnoreQueryFilters`, `SetProperty` y las demás reglas le siguen aplicando.

#### Scenario: [Arq] Exención acotada
- **WHEN** se valida el archivo del interceptor de auditoría
- **THEN** una asignación de `TenantId` se permite y cualquier otra infracción se reporta

### Requirement: Supabase client roles have no privileges on public
`anon` y `authenticated` SHALL NOT tener ningún privilegio sobre ninguna tabla ni secuencia de `public`, incluidas las creadas después por el migrador, porque RLS no frena `TRUNCATE`; `app_api`, con o sin `set role authenticated`, SHALL NOT poder vaciar ni borrar tablas y conserva solo `select`, `insert` y `update`. El estado final tras recrear `public`, migrar y ejecutar `database/roles/app_api.sql` (una sola transacción) SHALL cumplirlo.

#### Scenario: [Int] Sin privilegios para los roles de cliente de Supabase
- **WHEN** se recorren las tablas y secuencias de `public` con los permisos reales de la imagen, y se prueba una tabla creada después
- **THEN** `anon` y `authenticated` no tienen ningún privilegio, `app_api` con `set role authenticated` recibe 42501 en TRUNCATE, SELECT, INSERT, UPDATE y DELETE, y `app_api` directo conserva sus permisos legítimos

### Requirement: Changes with a composite key record their ids
El cambio de una fila cuya clave tiene varias columnas SHALL guardar esas columnas en el antes y el después. Con clave de una columna, el detalle SHALL seguir igual. Sin cambios reales SHALL NOT haber fila.

#### Scenario: [Int] Clave de varias columnas
- **WHEN** se cambia un vínculo, se cambia un registro con clave de una columna y se guarda un vínculo sin cambios
- **THEN** la fila del vínculo tiene sus dos ids, la otra tiene el mismo detalle de antes y no hay fila para el guardado sin cambios
