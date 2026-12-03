## MODIFIED Requirements

### Requirement: Only the audit interceptor writes audit_logs
En `src/`, solo el interceptor de auditoría SHALL crear filas de `AuditLog`. Fuera de `src/`, las únicas excepciones SHALL ser las funciones de la base que crean una academia, que renuevan su invitación OWNER y que aceptan una invitación, porque su autor todavía no es miembro de ella.

#### Scenario: [Arq] Nadie escribe audit_logs fuera del interceptor
- **WHEN** se revisa el código de `src/`
- **THEN** ningún archivo distinto del interceptor de auditoría crea `AuditLog` ni lo añade a un `DbSet`

### Requirement: No bulk operations or raw SQL outside the audit path
En `src/` SHALL NOT usarse `ExecuteUpdate`, `ExecuteDelete`, `ExecuteSql*`, `FromSql*` ni `SqlQuery*`, porque se saltan el interceptor de auditoría. Las únicas excepciones SHALL ser archivos justificados por ruta relativa completa: `TenantRouteFilter`, los handlers que solo leen (listar academias propias e invitar) y los que llaman a una función que audita el cambio (crear academia, enviar la invitación OWNER y aceptar una invitación).

#### Scenario: [Arq] Sin operaciones masivas ni SQL directo
- **WHEN** se revisa el código de `src/`
- **THEN** ningún archivo fuera de la lista de excepciones los usa

#### Scenario: [Arq] Sin acceso ADO.NET directo
- **WHEN** se revisa el código de `src/`
- **THEN** `CreateCommand`, `GetDbConnection`, `NpgsqlCommand`, `NpgsqlConnection`, `NpgsqlDataSource` y `ExecuteNonQuery/Scalar/Reader` solo aparecen en `RlsSessionInterceptor` y `TenantRouteFilter`
