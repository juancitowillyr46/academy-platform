# EP-07 — Notificaciones

**Estado:** Pendiente · **Prioridad:** MVP (enlaces `wa.me`) · **Esfuerzo:** 1 S

**Descripción**
Recordar los pagos sin integraciones costosas.
- **Incluye:** recordatorio por WhatsApp con enlace `wa.me`.
- **No incluye:** lista diaria, recibo por correo (Post-MVP), API oficial de WhatsApp (Futuro).

**Criterios de aceptación**
- Desde el estado de cuenta de María se obtiene un enlace que abre WhatsApp con el detalle de lo pendiente.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| GET | `/api/v1/tenants/{tenantId}/guardians/{guardianId}/reminder` | HU-07.01 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| [HU-07.01](hu-07-01-whatsapp-reminder.md) | Generar recordatorio por WhatsApp | MVP | S | HU-05.03 | Pendiente |
| [HU-07.02](hu-07-02-daily-reminder-list.md) | Lista diaria de recordatorios | Post-MVP | S | HU-07.01 | Pendiente |
| [HU-07.03](hu-07-03-email-receipt.md) | Recibo por correo | Post-MVP | M | EP-05 | Pendiente |
| [HU-07.04](hu-07-04-whatsapp-business-api.md) | API oficial de WhatsApp | Futuro | — | HU-07.01 | Pendiente |

Cada historia con criterios tiene su archivo en esta carpeta (enlazado en la tabla). El estado vive solo en esta tabla.
