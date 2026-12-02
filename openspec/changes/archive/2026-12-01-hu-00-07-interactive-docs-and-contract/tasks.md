## 1. Pruebas primero

- [x] 1.1 `[Int]` Production responde 404 en `/scalar` y `/openapi/v1.json`
- [x] 1.2 `[Int]` El documento declara Bearer, `tenantId` en rutas de academia y Problem Details en los errores
- [x] 1.3 `[Int]` `apps/api/openapi/v1.json` coincide con el documento generado (modo `UPDATE_OPENAPI=1` lo reescribe)

## 2. Implementación

- [x] 2.1 Paquetes en `Directory.Packages.props` y referencias en el host
- [x] 2.2 `Configuration/OpenApi*.cs` (servicios, transformadores Bearer y Problem Details, mapeo solo en Development) y una línea por bloque en `Program.cs`
- [x] 2.3 Prueba `OpenApiContractTests` con modo actualización (sustituye al paso de CI)

## 3. Cierre

- [x] 3.1 Regenerar `apps/api/openapi/v1.json`
- [x] 3.2 Aplicar impactos en `docs/` (6.2: contrato versionado y pruebas manuales)
- [x] 3.3 Marcar la historia como Hecha en la tabla de su épica
- [x] 3.4 `openspec validate --strict`
