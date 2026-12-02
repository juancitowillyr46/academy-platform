## 1. Pruebas primero

- [ ] 1.1 `[Int]` Production responde 404 en `/scalar` y `/openapi/v1.json`
- [ ] 1.2 `[Int]` El documento declara Bearer, `tenantId` en rutas de academia y Problem Details en los errores
- [ ] 1.3 `[Int]` `apps/api/openapi/v1.json` coincide con el documento generado

## 2. Implementación

- [ ] 2.1 Paquetes en `Directory.Packages.props` y referencias en el host
- [ ] 2.2 `Configuration/OpenApi*.cs` (servicios, transformadores Bearer y Problem Details, mapeo solo en Development) y una línea por bloque en `Program.cs`
- [ ] 2.3 Escritura de `apps/api/openapi/v1.json` en el build
- [ ] 2.4 Paso de verificación del contrato en `build-test` de `api.yml`

## 3. Cierre

- [ ] 3.1 Regenerar `apps/api/openapi/v1.json`
- [ ] 3.2 Aplicar impactos en `docs/` (6.2: contrato versionado y pruebas manuales)
- [ ] 3.3 Marcar la historia como Hecha en la tabla de su épica
- [ ] 3.4 `openspec validate --strict`
