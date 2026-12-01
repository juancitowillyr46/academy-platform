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
| [HU-03.05](hu-03-05-manage-venues.md) | Gestionar lugares de entrenamiento | MVP | S | EP-01 | Pendiente |
| [HU-03.06](hu-03-06-manage-schedule-templates.md) | Definir el horario estándar y otras plantillas | MVP | M | HU-03.05 | Pendiente |
| [HU-03.01](hu-03-01-create-group.md) | Crear grupo | MVP | S | HU-03.06 | Pendiente |
| [HU-03.07](hu-03-07-assign-template-to-group.md) | Asignar la plantilla a un grupo | MVP | S | HU-03.01 | Pendiente |
| [HU-03.02](hu-03-02-assign-player-to-group.md) | Asignar jugador a un grupo con número de camiseta | Post-MVP | S | HU-03.01, EP-02 | Pendiente |
| [HU-03.03](hu-03-03-change-group.md) | Cambiar de grupo | Post-MVP | S | HU-03.02 | Pendiente |
| [HU-03.08](hu-03-08-who-trains-today.md) | Ver quién entrena hoy | Post-MVP | S | HU-03.07 | Pendiente |
| [HU-03.04](hu-03-04-training-sessions.md) | Sesiones de entrenamiento y excepciones | Futuro | — | HU-03.07 | Pendiente |

Cada historia con criterios tiene su archivo en esta carpeta (enlazado en la tabla). El estado vive solo en esta tabla.
