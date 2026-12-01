# HU-03.01 Crear grupo
MVP · S · Depende de: HU-03.06

Épica: [EP-03](README.md) · Estado: ver la tabla de la épica

**Descripción:** como admin, quiero crear grupos por categoría, para organizar a los jugadores.

**Criterios de aceptación**
1. `[Int]` Dado un grupo con nombre y categoría, cuando lo creo sin indicar plantilla, entonces toma la plantilla por defecto → 201.
2. `[Int]` Dado un entrenador que no es miembro activo de la academia, entonces responde 404.
3. `[Unit]` Dado un rango de años con `birthYearTo` menor que `birthYearFrom`, entonces responde 400 `VALIDATION_ERROR`.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/groups` → 201 · `GET` → 200 (con el horario vigente resumido)
- Petición: `{ name, category, birthYearFrom, birthYearTo, coachMemberId, capacity, scheduleTemplateId? }`
- Respuesta: `{ id, name, category, coach, capacity, schedule: [{ weekday, startTime, endTime, venueName, area }] }`
- Errores: 400 `VALIDATION_ERROR` · 404

**Impacto en arquitectura:** —
**Impacto en documentación:** —
