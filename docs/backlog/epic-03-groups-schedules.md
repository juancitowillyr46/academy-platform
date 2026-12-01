# EP-03 — Grupos y horarios

**Estado:** Pendiente · **Prioridad:** MVP (parcial) · **Esfuerzo MVP:** 3 S + 1 M

**Descripción**
Organizar la academia en grupos con su lugar y horario de entrenamiento.
- **Incluye (MVP):** lugares, plantillas de horario, crear grupo, asignar plantilla.
- **No incluye:** asignar jugadores con camiseta y cambiar de grupo (Post-MVP), sesiones y asistencia (Futuro), sucursales (ADR 0021).

**Criterios de aceptación**
- Los Pumas tiene La Villa y Ukumari, el "Horario estándar" y la plantilla "Juvenil".
- Cada grupo muestra su horario semanal con lugar.
- Cambiar el estándar desde una fecha cambia el horario de todos los grupos que lo usan, sin perder la historia.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| GET · POST | `/api/v1/tenants/{tenantId}/venues` | HU-03.05 |
| PATCH · DELETE | `/api/v1/tenants/{tenantId}/venues/{venueId}` | HU-03.05 |
| GET · POST | `/api/v1/tenants/{tenantId}/schedule-templates` | HU-03.06 |
| PATCH · DELETE | `/api/v1/tenants/{tenantId}/schedule-templates/{templateId}` | HU-03.06 |
| PUT | `/api/v1/tenants/{tenantId}/schedule-templates/{templateId}/slots` | HU-03.06 |
| POST | `/api/v1/tenants/{tenantId}/schedule-templates/{templateId}/duplicate` | HU-03.06 |
| GET · POST | `/api/v1/tenants/{tenantId}/groups` | HU-03.01 |
| PATCH · DELETE | `/api/v1/tenants/{tenantId}/groups/{groupId}` | HU-03.01, HU-03.07 |
| GET | `/api/v1/tenants/{tenantId}/schedule?date=` | HU-03.08 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| HU-03.05 | Gestionar lugares de entrenamiento | MVP | S | EP-01 | Pendiente |
| HU-03.06 | Definir el horario estándar y otras plantillas | MVP | M | HU-03.05 | Pendiente |
| HU-03.01 | Crear grupo | MVP | S | HU-03.06 | Pendiente |
| HU-03.07 | Asignar la plantilla a un grupo | MVP | S | HU-03.01 | Pendiente |
| HU-03.02 | Asignar jugador a un grupo con número de camiseta | Post-MVP | S | HU-03.01, EP-02 | Pendiente |
| HU-03.03 | Cambiar de grupo | Post-MVP | S | HU-03.02 | Pendiente |
| HU-03.08 | Ver quién entrena hoy | Post-MVP | S | HU-03.07 | Pendiente |
| HU-03.04 | Sesiones de entrenamiento y excepciones | Futuro | — | HU-03.07 | Pendiente |

## HU-03.05 Gestionar lugares de entrenamiento
MVP · S · Depende de: EP-01 · Pendiente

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

## HU-03.06 Definir el horario estándar y otras plantillas
MVP · M · Depende de: HU-03.05 · Pendiente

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

## HU-03.01 Crear grupo
MVP · S · Depende de: HU-03.06 · Pendiente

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

## HU-03.07 Asignar la plantilla a un grupo
MVP · S · Depende de: HU-03.01 · Pendiente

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

## HU-03.02 Asignar jugador a un grupo con número de camiseta
Post-MVP · S · Depende de: HU-03.01, EP-02 · Pendiente — *por refinar*

**Descripción:** como admin, quiero asignar jugadores a un grupo con su número, para armar el plantel. Número único entre los vigentes (409 `JERSEY_NUMBER_TAKEN`); un jugador una vez por grupo vigente.

## HU-03.03 Cambiar de grupo
Post-MVP · S · Depende de: HU-03.02 · Pendiente — *por refinar*

**Descripción:** como admin, quiero mover a un jugador de grupo conservando el historial (se cierra la asignación anterior con `end_date`).

## HU-03.08 Ver quién entrena hoy
Post-MVP · S · Depende de: HU-03.07 · Pendiente — *por refinar*

**Descripción:** como entrenador, quiero ver qué grupos entrenan un día, a qué hora y dónde, para organizarme. `GET /api/v1/tenants/{tenantId}/schedule?date=&venueId=`, según las franjas vigentes ese día en la hora de la academia.

## HU-03.04 Sesiones de entrenamiento y excepciones
Futuro · — · Depende de: HU-03.07 · Pendiente — *por refinar*

**Descripción:** generar las sesiones de cada día a partir de las franjas vigentes, con excepciones (lluvia, cambio de cancha de un día) sin tocar la plantilla. Llega con la asistencia.
