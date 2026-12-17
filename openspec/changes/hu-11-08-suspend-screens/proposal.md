Historia: [docs/backlog/epic-11-web-foundations/hu-11-08-suspend-screens.md](../../../docs/backlog/epic-11-web-foundations/hu-11-08-suspend-screens.md)

# Proposal: HU-11.08 Suspender y reactivar desde el panel

## Antes de empezar

| | |
|---|---|
| Quién la programa | **Codex** |
| Rama | `hu-11-08-suspend-screens` |
| Depende de | HU-11.07 y **HU-01.15 (API, de Claude) fusionadas** |
| Leer | Diseños de HU-11.07 y HU-01.15, `apps/web/CLAUDE.md` |
| Bocetos | [W4 · Suspender](wireframes/W4-suspender.html) y [W5 · Estados y avisos](wireframes/W5-estados-y-avisos.html) (caja «Reactivar») |

## Why

El operador suspende y reactiva desde la lista, con una confirmación para no hacerlo por error.

## What Changes

- Acciones «Suspender» y «Reactivar» en la lista, cada una con su diálogo.

## Capabilities

### Modified Capabilities
- `web-academies` (la crea HU-11.07): suspender y reactivar.

## Impact

- `apps/web/src/features/academies/`. Sin cambios en la API ni en `packages/`.
- Documentación: ninguna.
