## MODIFIED Requirements

### Requirement: No bulk operations or raw SQL outside the audit path
En `src/` SHALL NOT usarse `ExecuteUpdate`, `ExecuteDelete`, `ExecuteSql*`, `FromSql*` ni `SqlQuery*`, salvo en los archivos justificados por ruta relativa completa (`TenantRouteFilter`, el handler que llama a la función de alta de academias y el handler que llama a la función de solo lectura que lista las academias propias, y el handler que invita miembros, que solo lee), porque se saltan el interceptor de auditoría.

#### Scenario: [Arq] Sin operaciones masivas ni SQL directo
- **WHEN** se revisa el código de `src/`
- **THEN** ningún archivo fuera de la lista de excepciones los usa

#### Scenario: [Arq] Sin acceso ADO.NET directo
- **WHEN** se revisa el código de `src/`
- **THEN** `CreateCommand`, `GetDbConnection`, `NpgsqlCommand`, `NpgsqlConnection`, `NpgsqlDataSource` y `ExecuteNonQuery/Scalar/Reader` solo aparecen en `RlsSessionInterceptor` y `TenantRouteFilter`
