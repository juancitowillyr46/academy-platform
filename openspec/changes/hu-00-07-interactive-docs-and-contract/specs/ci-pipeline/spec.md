## ADDED Requirements

### Requirement: CI verifies the OpenAPI contract is up to date
El job `build-test` de `api.yml` SHALL regenerar el contrato con el build y fallar, indicando que el contrato cambió, si `apps/api/openapi/v1.json` difiere del versionado.

#### Scenario: [V] Un endpoint cambia sin regenerar el contrato
- **WHEN** un PR cambia un endpoint sin commitear el `apps/api/openapi/v1.json` regenerado y corre CI
- **THEN** el paso de verificación falla con el mensaje "El contrato OpenAPI cambió: compila y commitea apps/api/openapi/v1.json" y el check `build-test` queda en rojo
