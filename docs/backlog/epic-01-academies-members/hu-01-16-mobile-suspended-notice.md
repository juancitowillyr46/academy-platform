# HU-01.16 Aviso de academia suspendida en el móvil
MVP · S · Depende de: HU-01.15

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-01-16-mobile-suspended-notice

**Descripción:** como miembro de una academia suspendida, quiero entender por qué no puedo usarla, para saber a quién acudir.

**Criterios de aceptación**
1. `[Unit]` Dada una respuesta 403 `TENANT_SUSPENDED` de la academia activa, entonces la app deja de mostrar sus datos, incluidos los guardados en memoria, y muestra el aviso de academia suspendida.
2. `[M]` En el móvil, el aviso no muestra el motivo, permite pasar a otra academia si la persona tiene una y permite cerrar sesión.

**Contrato:** sin rutas nuevas.

**Notas técnicas:** boceto 26b, aprobado el 2026-12-15. `GET /me/tenants` ya oculta las academias suspendidas.
**Impacto en arquitectura:** —
**Impacto en documentación:** [6.5](../../conventions.md#65-convenciones-del-móvil-expo--react-native) si cambia el manejo de errores.
