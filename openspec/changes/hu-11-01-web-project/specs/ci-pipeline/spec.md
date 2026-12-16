## ADDED Requirements

### Requirement: The web app is checked in CI
`web.yml` SHALL instalar, pasar lint, compilar y probar `apps/web` en cada PR y en `main` cuando cambien la web, `packages/`, el contrato o el workspace de pnpm, sin necesitar secretos.

#### Scenario: [V] PR que toca la web
- **WHEN** un PR cambia `apps/web`
- **THEN** `web.yml` corre lint, compilación y pruebas
