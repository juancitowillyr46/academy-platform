# HU-03.06 Definir el horario estándar y otras plantillas
MVP · M · Depende de: HU-03.05

Épica: [EP-03](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner o admin, quiero definir el horario estándar de la academia y variantes para las categorías que entrenan distinto, para no cargar el horario grupo por grupo.

**Criterios de aceptación**
1. `[Int]` Dada una plantilla, cuando envío su semana (día, hora de inicio y fin, lugar, zona), entonces quedan sus franjas vigentes → 200.
2. `[Int]` Dado un cambio con `validFrom`, entonces las franjas que cambian se cierran el día anterior y se crean las nuevas; las demás no se tocan.
3. `[Int]` Dadas dos franjas de la misma plantilla que se cruzan el mismo día, entonces responde 422 `SCHEDULE_OVERLAP` (y la base de datos lo impide).
4. `[Int]` Dada una plantilla marcada por defecto, entonces la anterior pierde la marca en la misma operación.
5. `[Int]` Dada una plantilla duplicada, entonces la copia tiene las mismas franjas vigentes y no es la de por defecto.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/schedule-templates` → 201 · `GET` → 200 (con sus franjas vigentes y cuántos grupos la usan)
- Petición: `{ name, isDefault }`
- `PUT /api/v1/tenants/{tenantId}/schedule-templates/{templateId}/slots` → 200
- Petición: `{ validFrom?, slots: [{ weekday, startTime, endTime, venueId, area }] }`
- `POST /api/v1/tenants/{tenantId}/schedule-templates/{templateId}/duplicate` → 201, petición `{ name }`
- `PATCH /api/v1/tenants/{tenantId}/schedule-templates/{templateId}` → 200, petición `{ name, isDefault, isActive }` · `DELETE` → 204 (usada por grupos → 409 `SCHEDULE_TEMPLATE_IN_USE`)
- Errores: 400 `VALIDATION_ERROR` · 409 `SCHEDULE_TEMPLATE_IN_USE` · 422 `SCHEDULE_OVERLAP`

**Notas técnicas:** tablas `schedule_templates`, `schedule_template_slots`; restricción de exclusión con `btree_gist`; horas locales de la academia. Dos plantillas en el mismo lugar y hora: se permite.
**Impacto en arquitectura:** requiere la extensión `btree_gist` en la migración.
**Impacto en documentación:** —
