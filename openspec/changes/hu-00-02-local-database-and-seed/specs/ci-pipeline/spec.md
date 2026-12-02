## ADDED Requirements

### Requirement: CI scans for secrets
CI SHALL ejecutar gitleaks sobre el repositorio en cada pull request y fallar si encuentra secretos; la cadena de conexión vive en User Secrets.

#### Scenario: [V] gitleaks no encuentra secretos
- **WHEN** corre el workflow en un PR
- **THEN** el paso de gitleaks termina sin hallazgos y el repositorio no contiene cadenas de conexión ni llaves
