## ADDED Requirements

### Requirement: Mobile CI runs typecheck, lint and tests
CI SHALL ejecutar typecheck, lint (con los límites de importación) y tests del móvil cuando cambian `apps/mobile/**` o `packages/**`, y SHALL fallar si una feature importa otra o `shared` importa una feature.

#### Scenario: [V] CI del móvil
- **WHEN** un PR cambia `apps/mobile/**` o `packages/**`
- **THEN** `mobile.yml` corre typecheck, lint y tests, y queda en verde; una importación prohibida lo deja en rojo
