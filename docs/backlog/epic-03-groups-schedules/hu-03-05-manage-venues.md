# HU-03.05 Gestionar lugares de entrenamiento
MVP · S · Depende de: EP-01

Épica: [EP-03](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner o admin, quiero registrar las canchas donde entrenamos, para usarlas en los horarios.

**Criterios de aceptación**
1. `[Int]` Dado un lugar nuevo con nombre, cuando lo creo, entonces queda activo → 201.
2. `[Int]` Dado un nombre repetido en la academia (sin distinguir mayúsculas), entonces responde 409 `VENUE_NAME_TAKEN`.
3. `[Int]` Dado un lugar con franjas vigentes, cuando lo desactivo, entonces responde 409 `VENUE_IN_USE`.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/venues` → 201 · `GET` → 200 (lista con `isActive`)
- `PATCH /api/v1/tenants/{tenantId}/venues/{venueId}` → 200 · `DELETE` → 204 (borrado lógico; con franjas → 409 `VENUE_IN_USE`)
- Petición: `{ name, address, city, mapsUrl, notes, isActive }`
- Errores: 400 `VALIDATION_ERROR` · 409 `VENUE_NAME_TAKEN` · 409 `VENUE_IN_USE`

**Notas técnicas:** tabla `venues`, con borrado lógico. Un lugar con franjas (vigentes o históricas) no se borra: se desactiva.
**Impacto en arquitectura:** primera tabla nueva del módulo Groups (migración).
**Impacto en documentación:** —
