Historia: docs/backlog/epic-10-mobile-foundations/hu-10-02-mobile-api-client.md

## Why

HU-10.02 Cliente de la API con TanStack Query: llamar a la API con un cliente generado del OpenAPI versionado, sin tipos escritos a mano ni estado duplicado.

## What Changes

- `packages/api-client`: tipos generados de `apps/api/openapi/v1.json` (`openapi-typescript`) y cliente tipado (`openapi-fetch`).
- `apps/mobile/src/shared/api`: cliente que pone `Authorization: Bearer` y la academia activa en `/api/v1/tenants/{tenantId}/...`; `QueryClientProvider` en el layout raíz.
- API: el OpenAPI documenta `code`, `traceId` y `errors` en todos los Problem Details, y los enteros quedan como `integer` (`JsonNumberHandling.Strict`).
- CI: `mobile.yml` también corre cuando cambia `v1.json` y falla si el cliente generado está desactualizado.
- Fuera de alcance: sesión real (HU-10.03), academia activa real (HU-10.05), mensajes de error y 401 (HU-10.04), pantallas.

## Capabilities

### New Capabilities

- `mobile-api-client`: cliente de la API del móvil.

### Modified Capabilities

- `ci-pipeline`: el cliente generado está al día.

## Impact

- Nuevo: `packages/api-client/src/schema.d.ts` (generado), `apps/mobile/src/shared/api/`.
- Cambia: `packages/api-client` (`package.json`, `index.ts`), `apps/mobile/app/_layout.tsx`, `apps/mobile/package.json`, `pnpm-lock.yaml`, `.github/workflows/mobile.yml`.
- API: `OpenApiOperationTransformer` y `ApiConventionsExtensions.ConfigureJson`; `apps/api/openapi/v1.json` regenerado. Sin rutas, consultas ni tablas nuevas.
- Docs: 6.2 (números estrictos, esquema de errores), 3.8 (cliente y TanStack Query existen).
