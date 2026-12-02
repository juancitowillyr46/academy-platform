Historia: [HU-00.07](../../../docs/backlog/epic-00-api-foundations/hu-00-07-interactive-docs-and-contract.md)

## Why

Hay que probar la API desde Scalar con un token de Supabase y tener el contrato OpenAPI versionado en el repositorio, para verificar endpoints y revisar cada cambio de contrato en el diff del PR (HU-00.07).

## What Changes

- Generación del documento OpenAPI desde el código (`Microsoft.AspNetCore.OpenApi`), documento `v1`, con el esquema de seguridad Bearer declarado y aplicado solo a los endpoints que exijan autorización.
- Scalar (`Scalar.AspNetCore`) en `/scalar` y `GET /openapi/v1.json`, mapeados únicamente en Development; en cualquier otro entorno responden 404.
- Archivo versionado `apps/api/openapi/v1.json`, generado por una prueba de integración en modo actualización (`UPDATE_OPENAPI=1`), nunca a mano.
- La verificación en CI es una prueba de integración dentro de `build-test`: compara el documento que sirve la API con `apps/api/openapi/v1.json` y falla indicando que el contrato cambió y cómo regenerarlo. No hay paso ni job nuevo en `api.yml`.
- Errores documentados como Problem Details (`application/problem+json`) vía transformador de documento.
- Configuración en `Configuration/OpenApi*.cs` del host; una línea por bloque en `Program.cs`. El esquema Bearer queda definido pero la autenticación real llega con HU-00.03.

## Capabilities

### New Capabilities
- `api-docs`: documento OpenAPI generado, Scalar solo en Development, contrato versionado.

### Modified Capabilities
- `ci-pipeline`: verificación de que `apps/api/openapi/v1.json` está al día.

## Impact

- Módulos: solo el host `AcademyPlatform.Api` (sin cambios en módulos ni tablas; sin migración).
- Paquetes: `Microsoft.AspNetCore.OpenApi`, `Scalar.AspNetCore` en `Directory.Packages.props`.
- CI: sin cambios en `api.yml`; la prueba corre en el paso `Test` de `build-test`.
- Documentación: [6.2](../../../docs/conventions.md#62-api-rest) (contrato versionado y pruebas manuales).
