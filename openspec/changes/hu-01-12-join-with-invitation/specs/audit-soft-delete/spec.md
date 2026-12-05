## MODIFIED Requirements

### Requirement: No bulk operations or raw SQL outside the audit path
En `src/` SHALL NOT usarse `ExecuteUpdate`, `ExecuteDelete`, `ExecuteSql*`, `FromSql*` ni `SqlQuery*`, porque se saltan el interceptor de auditoría. Las únicas excepciones SHALL ser archivos justificados por ruta relativa completa: `TenantRouteFilter`, los handlers cuyo SQL solo lee (listar academias propias, invitar, listar miembros, ver una invitación y unirse con ella) y los que llaman a una función que audita el cambio (crear academia, enviar la invitación OWNER y aceptar una invitación).

#### Scenario: [Arq] Sin operaciones masivas ni SQL directo
- **WHEN** se revisa el código de `src/`
- **THEN** ningún archivo fuera de la lista de excepciones los usa

#### Scenario: [Arq] Sin acceso ADO.NET directo
- **WHEN** se revisa el código de `src/`
- **THEN** `CreateCommand`, `GetDbConnection`, `NpgsqlCommand`, `NpgsqlConnection`, `NpgsqlDataSource` y `ExecuteNonQuery/Scalar/Reader` solo aparecen en `RlsSessionInterceptor` y `TenantRouteFilter`
