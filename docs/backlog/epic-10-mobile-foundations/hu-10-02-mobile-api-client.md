# HU-10.02 Cliente de la API con TanStack Query
MVP · S

Épica: [EP-10](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-10-02-mobile-api-client

**Descripción:** llamar a la API con el cliente generado desde el OpenAPI versionado, para no escribir tipos a mano ni duplicar estado. Llena `packages/api-client`, que HU-10.01 crea vacío.

**Criterios de aceptación**
1. `[Unit]` Cada llamada lleva `Authorization: Bearer` y la ruta `/api/v1/tenants/{tenantId}/...` con la academia activa.
2. `[V]` CI regenera el cliente desde `apps/api/openapi/v1.json` y falla si está desactualizado.

**Notas técnicas:** el token llega con HU-10.03 y la academia activa con HU-10.05; aquí el cliente las recibe como funciones y la prueba usa valores falsos. Para que el cliente generado tenga tipos útiles, la API documenta `code`, `traceId` y `errors` en todos sus Problem Details y deja de aceptar números escritos como texto (`JsonNumberHandling.Strict`): un número enviado como `"5"` responde 400 (decisión del Product Owner, iteración 25).
**Impacto en arquitectura:** `apps/api/openapi/v1.json` cambia (esquema de errores y enteros sin `string`).
**Impacto en documentación:** [6.2](../../conventions.md) (números estrictos y esquema de errores en el contrato); [3.8](../../mobile-architecture.md) (cliente y TanStack Query existen).
