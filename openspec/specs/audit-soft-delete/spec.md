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
`app_api` SHALL NOT poder ejecutar `DELETE` sobre tablas con borrado lógico, financieras ni legales.

#### Scenario: [Int] DELETE físico rechazado
- **WHEN** `app_api` ejecuta un `DELETE` sobre una de esas tablas
- **THEN** Postgres lo rechaza por falta de privilegio

### Requirement: Only the audit interceptor writes audit_logs
En `src/`, solo el interceptor de auditoría SHALL crear filas de `AuditLog`.

#### Scenario: [Arq] Nadie escribe audit_logs fuera del interceptor
- **WHEN** se revisa el código de `src/`
- **THEN** ningún archivo distinto del interceptor de auditoría crea `AuditLog` ni lo añade a un `DbSet`

### Requirement: Sensitive columns are left out of the audit
Una columna marcada como sensible (hashes, referencias a credenciales) SHALL NOT aparecer en el antes/después de `audit_logs`.

#### Scenario: [Int] Columna sensible fuera del historial
- **WHEN** se crea o modifica un registro con una columna sensible
- **THEN** `audit_logs` guarda los demás campos y no el valor ni el nombre de la columna sensible

### Requirement: A academy cannot modify or delete another academy's rows by id
Un miembro de la academia A SHALL NOT poder modificar ni borrar por id un registro de B, ni por la ruta de A ni por la de B.

#### Scenario: [Int] PUT y DELETE de un registro de B
- **WHEN** un miembro de A hace PUT o DELETE sobre un registro de B por la ruta de A y por la de B
- **THEN** recibe 404 y la fila de B queda intacta, sin `deleted_at`

### Requirement: No bulk operations or raw SQL outside the audit path
En `src/` SHALL NOT usarse `ExecuteUpdate`, `ExecuteDelete`, `ExecuteSql*`, `FromSql*` ni `SqlQuery*`, salvo en los archivos justificados por ruta relativa completa (hoy solo `TenantRouteFilter`), porque se saltan el interceptor de auditoría.

#### Scenario: [Arq] Sin operaciones masivas ni SQL directo
- **WHEN** se revisa el código de `src/`
- **THEN** ningún archivo fuera de la lista de excepciones los usa
