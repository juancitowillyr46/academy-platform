# ci-pipeline Specification

## Purpose

Integración continua de la API: en cada PR, restaurar, compilar sin advertencias, verificar el formato y ejecutar las pruebas no E2E.

## Requirements

### Requirement: API CI runs build and tests on every pull request
El workflow `.github/workflows/api.yml` SHALL ejecutar `dotnet build` y `dotnet test` en cada pull request que cambie `apps/api/**` o `database/**`, y el archivo del propio workflow.

#### Scenario: [V] CI corre build y pruebas en el PR
- **WHEN** se abre o actualiza un PR que cambia `apps/api/**`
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
