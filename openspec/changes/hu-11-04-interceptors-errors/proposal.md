Historia: [docs/backlog/epic-11-web-foundations/hu-11-04-interceptors-errors.md](../../../docs/backlog/epic-11-web-foundations/hu-11-04-interceptors-errors.md)

# Proposal: HU-11.04 Interceptores y manejo de errores

## Antes de empezar

| | |
|---|---|
| Quién la programa | **Codex** |
| Rama | `hu-11-04-interceptors-errors` |
| Depende de | HU-11.02 fusionada |
| Siguiente | HU-11.03 (necesita además HU-01.14, de Claude) |
| Leer | Errores en [6.2](../../../docs/conventions.md#62-api-rest), [6.4](../../../docs/conventions.md#64-convenciones-del-frontend-angular), `packages/domain/src/errors/`, `apps/web/CLAUDE.md` |

## Why

La sesión y los errores de la API se resuelven en un solo sitio, para que ninguna pantalla muestre detalles internos ni repita esta lógica.

## What Changes

- Interceptor de sesión: el token solo en llamadas a `/api`.
- Interceptor de errores: cada fallo llega a la pantalla como `ApiError` con `code`, errores por campo, `traceId` y mensaje en español; un 401 cierra la sesión.

## Capabilities

### New Capabilities
- `web-error-handling`: envío de la sesión y errores de la API en la web.

## Impact

- `apps/web/src/shared/http/` y `shared/auth/`. Sin cambios en la API.
- Usa `toUserMessage` y `fieldErrors` de `packages/domain`; no los duplica.
- **Delicada (sesión):** el Product Owner revisa el PR.
