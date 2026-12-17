Historia: [docs/backlog/epic-11-web-foundations/hu-11-07-academy-list-and-create.md](../../../docs/backlog/epic-11-web-foundations/hu-11-07-academy-list-and-create.md)

# Proposal: HU-11.07 Ver academias, crear una e invitar al dueño

## Antes de empezar

| | |
|---|---|
| Quién la programa | **Codex** |
| Rama | `hu-11-07-academy-list-and-create` |
| Depende de | HU-11.03 y HU-01.14 fusionadas; HU-01.01 y HU-01.09 (ya hechas) |
| Siguiente | HU-11.08 |
| Leer | [6.2](../../../docs/conventions.md#62-api-rest), [6.4](../../../docs/conventions.md#64-convenciones-del-frontend-angular), diseños de HU-01.14, 11.02 y 11.04 |
| Bocetos | [W2 · Academias](wireframes/W2-academias.html), [W3 · Crear](wireframes/W3-crear-academia.html), [W5 · Estados y avisos](wireframes/W5-estados-y-avisos.html) |

## Why

El operador deja de depender de Scalar para ver las academias y crear una con la invitación a su dueño.

## What Changes

- Pantalla «Academias»: búsqueda, filtro por estado, páginas y sus estados (cargando, vacía, sin resultados, error).
- Diálogo «Crear academia» con envío de la invitación y «Reenviar» en la lista.
- Sin «Suspender» ni «Reactivar»: son de HU-11.08.

## Capabilities

### New Capabilities
- `web-academies`: las academias en el panel del operador.

## Impact

- `apps/web/src/features/academies/`. Sin cambios en la API.
- `packages/domain`: el mensaje de `SLUG_TAKEN` pasa a «Esa dirección web ya está en uso. Escribe otra.» (W5). El móvil no crea academias.
- Documentación: ninguna.
