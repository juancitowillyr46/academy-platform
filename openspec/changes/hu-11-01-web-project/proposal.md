Historia: [docs/backlog/epic-11-web-foundations/hu-11-01-web-project.md](../../../docs/backlog/epic-11-web-foundations/hu-11-01-web-project.md)

# Proposal: HU-11.01 Proyecto Angular 21 con PrimeNG 21 y Tailwind CSS v4

## Antes de empezar

| | |
|---|---|
| Quién la programa | **Codex** (web) |
| Rama | `hu-11-01-web-project` |
| Depende de | Nada |
| Siguiente | HU-11.02 |
| Leer | [CLAUDE.md](../../../CLAUDE.md), [6.4](../../../docs/conventions.md#64-convenciones-del-frontend-angular), [6.3](../../../docs/testing.md), ADR 0036 y 0037 en [decisions.md](../../../docs/decisions.md) |
| Boceto | [W6 · Menú](wireframes/W6-menu.html), **variante A (claro)**; B y C se descartaron |

El flujo completo es el panel del operador: entrar, ver academias, crear una con la invitación a su dueño, suspenderla y reactivarla. Nada de dentro de una academia.

## Why

El operador usa hoy Scalar. Antes de cualquier pantalla hace falta `apps/web` compilando, con sus comprobaciones en CI y el menú del panel.

## What Changes

- `apps/web` nueva: Angular 21, PrimeNG 21, Tailwind CSS v4, TypeScript 5.9, dentro del workspace de pnpm, partiendo de [primefaces/sakai-ng](https://github.com/primefaces/sakai-ng) (MIT, con su aviso).
- Se mantienen las versiones de Sakai, sin llave de licencia (ADR 0037). Sakai tal cual ya se compiló y levantó en `apps/web` antes de tocar nada más.
- Menú lateral propio (W6, claro), que se abre y se cierra.
- Proxy de desarrollo `/api` hacia la API; la API no abre CORS.
- `web.yml`: instalar, lint, compilar y probar.

## Capabilities

### New Capabilities
- `web-app`: la base del panel web: cómo se compila y se comprueba, su menú y cómo llama a la API.

### Modified Capabilities
- `ci-pipeline`: la web se comprueba en cada PR que la toca.

## Impact

- `apps/web/` (nueva), `pnpm-workspace.yaml`, `pnpm-lock.yaml`, `.github/workflows/web.yml`.
- Sin cambios en la API, la base ni el móvil. **Riesgo para el móvil:** el `override` de `lightningcss` del workspace (ver diseño).
- Documentación: [6.4](../../../docs/conventions.md#64-convenciones-del-frontend-angular), [6.3](../../../docs/testing.md), `apps/web/CLAUDE.md` (nuevo), `CLAUDE.md`, `README.md`.
