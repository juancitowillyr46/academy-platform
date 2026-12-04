# HU-02.12 Cambiar el estado de un jugador
MVP · S · Depende de: HU-02.01

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-02-12-change-player-status

**Descripción:** como owner o admin, quiero marcar a un jugador como activo, inactivo o graduado, para distinguir a quienes siguen en la academia.

**Criterios de aceptación**
1. `[Int]` Dado un jugador, cuando le pongo cualquier estado (ACTIVE, INACTIVE, GRADUATED), entonces se guarda → 200, también para volver a ACTIVE.
2. `[Int]` Dado el estado que ya tiene, entonces responde 200 y nada cambia, tampoco el historial.
3. `[Int]` Dado un STAFF o VIEWER, entonces responde 403 `INSUFFICIENT_ROLE` y la base también lo impide. OWNER y ADMIN pueden.
4. `[Int]` Dado un jugador de otra academia, entonces responde 404 y nada cambia.
5. `[Int]` Dado un jugador que no existe, o una persona que no es jugador, entonces responde 404 `RESOURCE_NOT_FOUND`.
6. `[Unit]` `[Int]` Dado un estado vacío, entonces responde 400 `VALIDATION_ERROR` con el campo; un valor fuera de la lista responde 400 `VALIDATION_ERROR` sin el campo (HU-00.11).
7. `[Int]` Dado un fallo al guardar, entonces nada cambia.
8. `[Int]` Dado un cambio, entonces `audit_logs` guarda el autor, la fecha y el estado antes y después.

**Contrato**
- `PATCH /api/v1/tenants/{tenantId}/players/{playerId}` (OWNER, ADMIN) → 200
- Petición: `{ status }`, obligatorio.
- Respuesta: `{ id, status }`
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND`

**Notas técnicas:** la búsqueda (HU-02.08) ya filtra por estado. Qué pasa con inscripciones y mensualidades se prueba en HU-04.03 y HU-04.05. La misma ruta servirá para la posición y el pie (HU-02.05).
**Impacto en arquitectura:** —
**Impacto en documentación:** [5.4](../../data-model.md), `players`: OWNER y ADMIN modifican.
