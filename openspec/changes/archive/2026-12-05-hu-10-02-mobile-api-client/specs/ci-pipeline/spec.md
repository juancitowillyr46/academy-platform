## ADDED Requirements

### Requirement: CI verifies the generated API client is up to date
CI SHALL regenerar `packages/api-client` desde `apps/api/openapi/v1.json` cuando cambian el móvil, los paquetes o ese archivo, y SHALL fallar si el cliente generado difiere del que está en el repositorio.

#### Scenario: [V] Cliente desactualizado
- **WHEN** un PR cambia `apps/api/openapi/v1.json` sin regenerar el cliente
- **THEN** `mobile.yml` queda en rojo; con el cliente regenerado queda en verde
