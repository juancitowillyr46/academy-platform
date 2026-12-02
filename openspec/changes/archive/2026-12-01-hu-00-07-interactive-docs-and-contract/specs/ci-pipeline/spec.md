## ADDED Requirements

### Requirement: CI verifies the OpenAPI contract is up to date
El job `build-test` de `api.yml` SHALL ejecutar una prueba de integración que compare el documento OpenAPI que sirve la API con `apps/api/openapi/v1.json` y falle, indicando que el contrato cambió y cómo regenerarlo, si difieren.

#### Scenario: [V] Un endpoint cambia sin regenerar el contrato
- **WHEN** un PR cambia un endpoint sin commitear el `apps/api/openapi/v1.json` regenerado y corre CI
- **THEN** la prueba del contrato falla con un mensaje que indica que el contrato cambió y que se regenera con `UPDATE_OPENAPI=1 dotnet test`, y el check `build-test` queda en rojo
