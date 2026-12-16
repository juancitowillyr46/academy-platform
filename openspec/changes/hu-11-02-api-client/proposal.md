Historia: [docs/backlog/epic-11-web-foundations/hu-11-02-api-client.md](../../../docs/backlog/epic-11-web-foundations/hu-11-02-api-client.md)

# Proposal: HU-11.02 Cliente de la API en la web

## Antes de empezar

| | |
|---|---|
| Quién la programa | **Dos, en la misma rama y el mismo PR:** primero **Claude** (contrato de la API y móvil, criterio 3) y después **Codex** (servicio de la web, criterios 1 y 2) |
| Rama | `hu-11-02-api-client` |
| Depende de | HU-11.01 fusionada |
| Siguiente | HU-11.04 |
| Leer | [6.4](../../../docs/conventions.md#64-convenciones-del-frontend-angular), «Versionado» en [6.2](../../../docs/conventions.md#62-api-rest), `apps/web/CLAUDE.md` |

## Why

La web debe llamar a la API con `HttpClient` y los tipos generados. Hoy el contrato no sirve para eso: 19 enumerados están vacíos (`unknown`) y 15 operaciones no declaran `tenantId`.

## What Changes

- **API (Claude):** `v1.json` declara los valores de cada enumerado y todos los parámetros de ruta. Lo que viaja por la red no cambia.
- **Móvil (Claude):** compila y pasa sus pruebas con los tipos regenerados.
- **Web (Codex):** un servicio pequeño `ApiClient` en `shared/http/`.

## Capabilities

### New Capabilities
- `web-api-client`: cómo la web llama a la API solo con rutas, métodos y datos del contrato.

### Modified Capabilities
- `api-docs`: el contrato declara enumerados y parámetros de ruta.

## Impact

- API: transformadores de OpenAPI en el host; `apps/api/openapi/v1.json`; `packages/api-client/src/schema.d.ts`.
- Móvil: solo lo que el compilador pida. Web: `src/shared/http/`.
- Documentación: [6.4](../../../docs/conventions.md#64-convenciones-del-frontend-angular) (llamadas a la API).
