# HU-10.02 Cliente de la API con TanStack Query
MVP · S

Épica: [EP-10](README.md) · Estado: ver la tabla de la épica

**Descripción:** llamar a la API con el cliente generado desde el OpenAPI versionado, para no escribir tipos a mano ni duplicar estado. Llena `packages/api-client`, que HU-10.01 crea vacío.

**Criterios de aceptación**
1. `[Unit]` Cada llamada lleva `Authorization: Bearer` y la ruta `/api/v1/tenants/{tenantId}/...` con la academia activa.
2. `[V]` CI regenera el cliente desde `apps/api/openapi/v1.json` y falla si está desactualizado.
