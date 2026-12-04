## MODIFIED Requirements

### Requirement: Physical DELETE is rejected by the database
`app_api` SHALL NOT poder ejecutar `DELETE` sobre tablas con borrado lógico, financieras ni legales. La única tabla donde SHALL poder borrar es `guardian_links`, una relación pura.

#### Scenario: [Int] DELETE físico rechazado
- **WHEN** `app_api` ejecuta un `DELETE` sobre una de esas tablas, y se revisan sus permisos en todas las tablas
- **THEN** Postgres lo rechaza por falta de privilegio, y `guardian_links` es la única con `DELETE`
