Historia: [HU-00.06](../../../docs/backlog/epic-00-api-foundations/hu-00-06-cross-cutting-conventions.md)

## Why

# HU-00.06 Convenciones transversales de datos y API

Aplicar las convenciones de datos y API de forma automática (enums, errores, JSON, validación, configuración) para que todas las funcionalidades respondan igual sin repetir código.

## What Changes

- `UpperSnakeEnumConverter<T>` (EF Core) con diccionarios precalculados, aplicado en bucle a todos los enums.
- Tipos `Result`, `Result<T>` y `Error` y un único `ToProblem` que los traduce a Problem Details.
- Manejo global de errores: Problem Details con `code` y `traceId`, sin stack trace ni SQL (400, 404, 405, 500).
- Filtro de endpoint de FluentValidation: 400 `VALIDATION_ERROR` con `errors` por campo.
- Opciones JSON: camelCase, enums `UPPER_SNAKE`, fechas ISO 8601, ids como texto.
- Modelo `PagedResult<T>` de listas paginadas (`pageSize` máximo 100).
- Validación de opciones al arrancar (`ValidateOnStart`) con mensaje que nombra la sección.
- Mecanismo del test que compara cada enum con el `check` de su columna.

## Capabilities

### New Capabilities
- `api-conventions`: convenciones transversales de datos y API (enums, errores, JSON, paginación, configuración).

### Modified Capabilities
(ninguna)

## Impact

- Módulos: `Shared.Kernel` (Result, Error, PagedResult), `Shared.Infrastructure` (conversor, ToProblem, filtro, opciones), host `AcademyPlatform.Api` (configuración en archivos de extensión propios; una línea nueva en `Program.cs`).
- Tablas: ninguna. Sin migración. Sin endpoints de tenant (no aplica aislamiento).
- Docs: la historia no declara impacto en arquitectura ni documentación.
- `apps/api/openapi/v1.json` no existe todavía (HU-00.07): no se genera.
