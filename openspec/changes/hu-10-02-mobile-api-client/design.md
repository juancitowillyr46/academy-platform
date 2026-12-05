## Context

- **Verificado:** el OpenAPI es 3.1.1 con 24 operaciones. Los 401, 404 y 500 que agrega `OpenApiOperationTransformer` usan `ApiProblem` (con `code` y `traceId`, sin `errors`), pero los 61 `.ProducesProblem(...)` de los endpoints usan el `ProblemDetails` del framework, sin `code`. Hay 87 enteros `["integer","string"]` porque la API acepta números como texto. Las claves de `errors` son rutas camelCase (`player.firstName`).
- **Sin verificar:** el generador no se pudo ejecutar antes de proponer (descarga denegada). Primera tarea: generar y comprobar que `openapi-fetch` funciona en Jest, en Expo Go y en la web.
- **Sin contrato propio:** la historia consume los endpoints existentes.

## Goals / Non-Goals

**Goals:** cliente generado, token y academia en cada llamada, TanStack Query montado, CI que detecta un cliente desactualizado.

**Non-Goals:** sesión, selección de academia, mensajes de error, 401, pantallas.

## Decisions

- **`openapi-typescript` + `openapi-fetch`:** solo se generan tipos (`schema.d.ts`); el cliente es una librería mínima que usa `fetch`. Frente a orval o hey-api, no genera código de hooks que haya que revisar en cada PR. Script `generate` en `packages/api-client`; `index.ts` exporta `paths`, `components` y `createClient`.
- **`shared/api/client.ts`:** `createApiClient({ baseUrl, getToken, getTenantId })` con un middleware de `openapi-fetch` que pone `Authorization: Bearer <token>` y, en las rutas con `{tenantId}`, la academia activa. La feature no pasa `tenantId`. Si no hay token o academia, la llamada falla antes de salir (no se envía una petición incompleta). La instancia de la app, con `baseUrl` de `EXPO_PUBLIC_API_URL`, la crea HU-10.03, que es cuando existe un token; si la feature pasa un `tenantId`, la academia activa lo reemplaza.
- **TanStack Query:** un `QueryClient` en `shared/api/query-client.ts` y su proveedor en `app/_layout.tsx`. Valores por defecto; los reintentos ante errores se deciden en HU-10.04.
- **OpenAPI:** el transformer registra `ApiProblem` (ahora con `Errors` opcional) como componente y lo referencia desde todas las respuestas `application/problem+json`; un transformador de documento quita el `ProblemDetails` del framework, que queda sin uso. `ConfigureJson` pone `NumberHandling = JsonNumberHandling.Strict`: un número como texto en el cuerpo responde 400 `VALIDATION_ERROR` (parámetros de ruta y query no cambian).
- **CI:** `mobile.yml` agrega `apps/api/openapi/v1.json` a sus `paths` y un paso `pnpm --filter @academy-platform/api-client generate` seguido de `git diff --exit-code packages/api-client`.

## Archivos

- `apps/api/src/Hosts/AcademyPlatform.Api/Configuration/OpenApiOperationTransformer.cs`, `apps/api/src/Shared/AcademyPlatform.Shared.Infrastructure/Http/ApiConventionsExtensions.cs`, `apps/api/openapi/v1.json`.
- `packages/api-client/` (`package.json`, `src/index.ts`, `src/schema.d.ts`).
- `apps/mobile/`: `package.json`, `src/shared/api/client.ts`, `src/shared/api/query-client.ts`, `app/_layout.tsx`, `__tests__/api-client.test.ts`.
- `.github/workflows/mobile.yml`, `pnpm-lock.yaml`.

## Migration Plan

Sin migraciones.

## Risks / Trade-offs

- [`Strict` rechaza números como texto que hoy se aceptan] → ningún cliente propio existe aún; queda en 6.2.
- [`openapi-fetch` no funciona en React Native] → se prueba primero; plan B: `fetch` directo con los mismos tipos generados.
- [Cambio en la API sin regenerar el cliente] → el paso de CI lo detecta.
