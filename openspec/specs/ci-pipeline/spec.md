# ci-pipeline Specification

## Purpose

Integración continua de la API: en cada PR, restaurar, compilar sin advertencias, verificar el formato y ejecutar las pruebas no E2E. Del móvil (HU-10.01): typecheck, lint con límites de importación y pruebas.

## Requirements

### Requirement: API CI runs build and tests on every pull request
El workflow `.github/workflows/api.yml` SHALL ejecutar `dotnet build` y `dotnet test` en cada pull request, también si solo cambia documentación, porque `build-test` es un control obligatorio.

#### Scenario: [V] CI corre build y pruebas en el PR
- **WHEN** se abre o actualiza un PR
- **THEN** el workflow `api.yml` ejecuta build y pruebas, y el PR no puede integrarse si fallan

### Requirement: CI enforces code style
CI SHALL fallar cuando el código no respete `.editorconfig` o los analizadores, mediante `EnforceCodeStyleInBuild` en `dotnet build` y `dotnet format --verify-no-changes`.

#### Scenario: [V] Un cambio viola el estilo
- **WHEN** un cambio no respeta `.editorconfig` o un analizador y corre CI
- **THEN** `dotnet build` o `dotnet format --verify-no-changes` falla y el workflow queda en rojo

### Requirement: CI scans for secrets
CI SHALL ejecutar gitleaks sobre el repositorio en cada pull request y fallar si encuentra secretos; la cadena de conexión vive en User Secrets.

#### Scenario: [V] gitleaks no encuentra secretos
- **WHEN** corre el workflow en un PR
- **THEN** el paso de gitleaks termina sin hallazgos y el repositorio no contiene cadenas de conexión ni llaves

### Requirement: CI verifies the OpenAPI contract is up to date
El job `build-test` de `api.yml` SHALL ejecutar una prueba de integración que compare el documento OpenAPI que sirve la API con `apps/api/openapi/v1.json` y falle, indicando que el contrato cambió y cómo regenerarlo, si difieren.

#### Scenario: [V] Un endpoint cambia sin regenerar el contrato
- **WHEN** un PR cambia un endpoint sin commitear el `apps/api/openapi/v1.json` regenerado y corre CI
- **THEN** la prueba del contrato falla con un mensaje que indica que el contrato cambió y que se regenera con `UPDATE_OPENAPI=1 dotnet test`, y el check `build-test` queda en rojo

### Requirement: Mobile CI runs typecheck, lint and tests
CI SHALL ejecutar typecheck, lint (con los límites de importación) y tests del móvil cuando cambian `apps/mobile/**` o `packages/**`, y SHALL fallar si una feature importa otra o `shared` importa una feature.

#### Scenario: [V] CI del móvil
- **WHEN** un PR cambia `apps/mobile/**` o `packages/**`
- **THEN** `mobile.yml` corre typecheck, lint y tests, y queda en verde; una importación prohibida lo deja en rojo

### Requirement: CI verifies the generated API client is up to date
CI SHALL regenerar `packages/api-client` desde `apps/api/openapi/v1.json` cuando cambian el móvil, los paquetes o ese archivo, y SHALL fallar si el cliente generado difiere del que está en el repositorio.

#### Scenario: [V] Cliente desactualizado
- **WHEN** un PR cambia `apps/api/openapi/v1.json` sin regenerar el cliente
- **THEN** `mobile.yml` queda en rojo; con el cliente regenerado queda en verde
