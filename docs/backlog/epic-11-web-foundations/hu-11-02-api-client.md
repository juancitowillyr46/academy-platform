# HU-11.02 Cliente de la API en la web
MVP · S · Depende de: HU-11.01

Épica: [EP-11](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-11-02-api-client

**Descripción:** llamar a la API desde Angular con `HttpClient` y los tipos generados del contrato, sin escribir tipos a mano.

**Criterios de aceptación**
1. `[Unit]` Dada una ruta y un método del contrato, entonces el servicio envía la petición con sus parámetros codificados, sin los filtros vacíos, y sin un parámetro de ruta no envía nada.
2. `[V]` Una ruta, un método, un cuerpo o un filtro que no estén en el contrato no compilan.
3. `[V]` El contrato declara los valores de todos los enumerados y todos los parámetros de cada ruta, y el móvil sigue compilando con los tipos regenerados.

**Contrato:** sin rutas nuevas; `v1.json` cambia sin cambiar lo que viaja por la red.

**Notas técnicas:** servicio propio pequeño en `shared/http/` sobre `HttpClient`, con los tipos de `packages/api-client`; no usa `ng-openapi-gen`. Los parámetros de ruta se tipan desde la propia dirección. Hoy hay 19 enumerados vacíos en `v1.json` y 15 operaciones sin declarar `tenantId`.
**Impacto en arquitectura:** servicio `ApiClient` en la web (ADR 0036).
**Impacto en documentación:** [6.4](../../conventions.md#64-convenciones-del-frontend-angular) (llamadas a la API).
