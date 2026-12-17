# HU-11.04 Interceptores y manejo de errores
MVP · S · Depende de: HU-11.02

Épica: [EP-11](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-11-04-interceptors-errors

**Descripción:** enviar la sesión en cada llamada y mostrar los errores de la API en español desde un solo sitio.

**Criterios de aceptación**
1. `[Unit]` Dada una sesión, entonces el token se envía solo en las llamadas a `/api`.
2. `[Unit]` Dado un Problem Details, entonces la pantalla recibe su `code`, sus errores por campo y su `traceId`, y el mensaje sale del catálogo de `packages/domain`.
3. `[Unit]` Dada una respuesta que no es Problem Details o la falta de conexión, entonces se muestra un mensaje genérico sin detalles internos.
4. `[Unit]` Dado un 401, entonces se cierra la sesión y se vuelve a la pantalla de entrada.

**Contrato:** sin rutas.

**Notas técnicas:** interceptores funcionales en `shared/http/`.
**Impacto en arquitectura:** —
**Impacto en documentación:** —
