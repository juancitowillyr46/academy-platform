# HU-03.07 Asignar la plantilla a un grupo
MVP · S · Depende de: HU-03.01

Épica: [EP-03](README.md) · Estado: ver la tabla de la épica

**Descripción:** como admin, quiero cambiar la plantilla de horario de un grupo, para las categorías que entrenan distinto.

**Criterios de aceptación**
1. `[Int]` Dada otra plantilla activa, cuando la asigno, entonces el grupo muestra su horario → 200.
2. `[Int]` Dado `scheduleTemplateId` vacío, entonces el grupo queda sin horario fijo.
3. `[Int]` Dada una plantilla inactiva o de otra academia, entonces responde 404.

**Contrato**
- `PATCH /api/v1/tenants/{tenantId}/groups/{groupId}` → 200
- Petición: `{ scheduleTemplateId }` (también los demás campos del grupo)
- Errores: 404

**Impacto en arquitectura:** —
**Impacto en documentación:** —
