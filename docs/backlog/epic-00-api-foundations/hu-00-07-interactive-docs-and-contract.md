# HU-00.07 Documentación interactiva y contrato versionado
MVP · M · Depende de: HU-00.06

Épica: [EP-00](README.md) · Estado: ver la tabla de la épica
Cambio: openspec/changes/hu-00-07-interactive-docs-and-contract

**Descripción:** probar la API desde Scalar con un token de Supabase y tener el contrato OpenAPI versionado, para verificar endpoints y revisar cada cambio de contrato en el PR.

**Criterios de aceptación**
1. `[Int]` Dado Production, cuando pido `/scalar` o `/openapi/v1.json`, entonces responde 404.
2. `[Int]` Dado el documento OpenAPI, entonces declara el esquema Bearer, lo aplica a los endpoints protegidos y muestra `tenantId` en las rutas de academia.
3. `[V]` Dado un cambio de endpoint sin regenerar `apps/api/openapi/v1.json`, cuando corre CI, entonces falla indicando que el contrato cambió.
4. `[M]` En Development, un token pegado en Scalar se envía como `Authorization: Bearer …`; los errores documentados usan Problem Details.

**Contrato:** `GET /openapi/v1.json` · `GET /scalar` (solo Development).
**Notas técnicas:** el OpenAPI se genera desde el código (Minimal APIs); no se escribe a mano.
**Impacto en arquitectura:** —
**Impacto en documentación:** [6.2](../../conventions.md#62-api-rest) (contrato versionado).
