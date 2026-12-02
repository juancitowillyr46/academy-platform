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
3. **Archivo versionado:** lo genera la prueba de integración `OpenApiContractTests`: arranca el host con `WebApplicationFactory` en Development (cadena de conexión ficticia, la base no se usa), pide `/openapi/v1.json` y lo compara con `apps/api/openapi/v1.json`. Con la variable de entorno `UPDATE_OPENAPI=1` reescribe el archivo en lugar de comparar. No se usa `Microsoft.Extensions.ApiDescription.Server`.
4. **Verificación en CI:** es esa misma prueba, que corre en el paso `Test` de `build-test`; falla con "El contrato OpenAPI cambió: ejecuta `UPDATE_OPENAPI=1 dotnet test --filter OpenApiContract` y commitea apps/api/openapi/v1.json". No se cambia `api.yml`.
5. **Bearer:** el transformador de documento declara `components.securitySchemes.Bearer` (`http`, `bearer`, `bearerFormat: JWT`) y un transformador de operación añade `security` solo a los endpoints con metadata `IAuthorizeData`. Hoy ningún endpoint la tiene; HU-00.03 solo agrega `RequireAuthorization()` y regenera `v1.json`, sin tocar esta configuración.
6. **Problem Details:** el transformador de operación agrega las respuestas de error comunes (400, 401 si protegido, 404, 500) con `application/problem+json` y el esquema `ProblemDetails` (incluye `code`, `traceId`).
7. **Tests:** `[Int]` con `WebApplicationFactory` y `UseEnvironment("Production"/"Development")`. Como aún no hay endpoints protegidos, la lógica de Bearer y `tenantId` se prueba con un endpoint de prueba añadido en la fábrica de tests; HU-00.03 cerrará el criterio con una prueba de que `/dev/me` aparece protegido.

## Risks / Trade-offs

- El archivo se escribe con LF (`.gitattributes` ya fija `eol=lf` para todo el repositorio) y la comparación normaliza los saltos de línea.
- Riesgo de conflicto con HU-00.03 en `Program.cs` y `v1.json`: se mitiga con archivos propios y regenerando `v1.json` al actualizar.
