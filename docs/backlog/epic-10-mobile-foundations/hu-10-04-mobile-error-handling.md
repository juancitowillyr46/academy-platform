# HU-10.04 Manejo de errores
MVP · S

Épica: [EP-10](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-10-04-mobile-error-handling

**Descripción:** como usuario, quiero mensajes de error claros, para entender qué pasó. Los mensajes viven en `packages/domain`, que HU-10.01 crea vacío.

**Criterios de aceptación**
1. `[Unit]` Un Problem Details se traduce al mensaje en español según su `code`; un `code` desconocido muestra un mensaje genérico con el `traceId`.
2. `[Unit]` Los `errors` de validación se asignan a los campos del formulario.
3. `[Unit]` Un 401 llama al cierre de sesión que registra la app (la sesión y el login reales los conecta HU-10.03).
