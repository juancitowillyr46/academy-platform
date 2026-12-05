Historia: docs/backlog/epic-10-mobile-foundations/hu-10-04-mobile-error-handling.md

## Why

HU-10.04 Manejo de errores: que el usuario entienda qué pasó cuando la API responde con un error.

## What Changes

- `packages/domain`: lectura del Problem Details, mensaje en español por `code` (catálogo de 6.2) y mensaje genérico con el `traceId` para un `code` desconocido; errores de validación por campo.
- `apps/mobile/src/shared/errors`: asigna los errores de validación a un formulario de React Hook Form.
- `apps/mobile/src/shared/api`: un 401 llama al cierre de sesión que registra la app.
- Fuera de alcance: la sesión y el login reales (HU-10.03, criterio 3), la pantalla de error con "Reintentar" (llega con las pantallas), códigos fuera de 6.2.

## Capabilities

### New Capabilities

- `mobile-error-handling`: errores de la API en el móvil.

### Modified Capabilities

(ninguna)

## Impact

- Nuevo: `packages/domain/src/errors/`, `apps/mobile/src/shared/errors/`.
- Cambia: `apps/mobile/src/shared/api/client.ts` (de HU-10.02), `apps/mobile/package.json` (`react-hook-form`), `pnpm-lock.yaml`.
- Sin cambios en la API, la base ni el contrato. Depende de HU-10.02.
- Docs: 3.8 (errores existen).
