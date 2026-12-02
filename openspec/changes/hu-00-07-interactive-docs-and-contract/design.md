## Context

El host `AcademyPlatform.Api` aún no tiene endpoints de negocio (solo `GET /health/db`); la autenticación llega con HU-00.03 (en paralelo; se fusiona después). No hay tablas ni migración.

## Goals / Non-Goals

**Goals:** documento OpenAPI generado, Scalar en Development, `v1.json` versionado y verificado en CI, Bearer preparado.
**Non-Goals:** autenticación, `/dev/me`, clientes generados (`packages/api-client`), documentación de endpoints de módulos.

## Contrato

- `GET /openapi/v1.json` (200, `application/json`, solo Development; otro entorno: 404).
- `GET /scalar` (200 HTML, solo Development; otro entorno: 404).
- Sin petición, sin errores propios: no hay `code` nuevo en el catálogo.

## Decisions

1. **Generación:** `Microsoft.AspNetCore.OpenApi` (`AddOpenApi("v1")`) con transformadores en `Configuration/OpenApiConfiguration.cs` (`AddApiDocumentation()` / `UseApiDocumentation()`), y `OpenApiBearerTransformer.cs`, `OpenApiProblemDetailsTransformer.cs`. En `Program.cs`, una línea por bloque.
2. **Mapeo condicional:** `MapOpenApi()` y `MapScalarApiReference()` solo si `app.Environment.IsDevelopment()`. En Production no hay ruta, por lo tanto 404.
3. **Archivo versionado:** `Microsoft.Extensions.ApiDescription.Server` con `OpenApiGenerateDocuments`, `OpenApiDocumentsDirectory=$(MSBuildProjectDirectory)/../../../openapi` y `OpenApiGenerateDocumentsOptions=--document-name v1` escribe `apps/api/openapi/v1.json` en cada build. La herramienta arranca el host con un servidor falso, de modo que no necesita base de datos; si el arranque la requiriera se resolverá en implementación (ver riesgos).
4. **Verificación en CI:** nuevo paso en `build-test` justo después de `Build`: `git diff --exit-code -- apps/api/openapi/v1.json || { echo "::error::El contrato OpenAPI cambió..."; exit 1; }`. Un archivo nuevo sin versionar también falla (`git status --porcelain`). No se crea un job aparte: así no cambia el check obligatorio `build-test`.
5. **Bearer:** el transformador de documento declara `components.securitySchemes.Bearer` (`http`, `bearer`, `bearerFormat: JWT`) y un transformador de operación añade `security` solo a los endpoints con metadata `IAuthorizeData`. Hoy ningún endpoint la tiene; HU-00.03 solo agrega `RequireAuthorization()` y regenera `v1.json`, sin tocar esta configuración.
6. **Problem Details:** el transformador de operación agrega las respuestas de error comunes (400, 401 si protegido, 404, 500) con `application/problem+json` y el esquema `ProblemDetails` (incluye `code`, `traceId`).
7. **Tests:** `[Int]` con `WebApplicationFactory` y `UseEnvironment("Production"/"Development")`; el contrato versionado se compara contra el documento servido en Development (normalizando fin de línea).

## Risks / Trade-offs

- El build en Windows y Linux debe producir un JSON idéntico (saltos de línea, orden): se fija con `.gitattributes` (`apps/api/openapi/*.json text eol=lf`) si hace falta.
- Si el arranque del host para generar el documento exige la cadena de conexión, se dará un valor ficticio solo para la generación (nunca un secreto).
- Riesgo de conflicto con HU-00.03 en `Program.cs` y `v1.json`: se mitiga con archivos propios y regenerando `v1.json` al actualizar.
