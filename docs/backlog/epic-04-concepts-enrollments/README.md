# EP-04 — Conceptos e inscripciones

**Estado:** En curso · **Prioridad:** MVP · **Esfuerzo:** 4 S + 5 M

**Descripción**
Que la academia defina lo que cobra e inscriba jugadores generando sus cobros.
- **Incluye:** conceptos, paquetes, inscripción, cobro suelto, anulación, mensualidades automáticas.
- **No incluye:** pausar o finalizar inscripciones, descuentos por hermanos o becas (Post-MVP).

**Criterios de aceptación**
- Juan se inscribe con "Promo enero 2027" y quedan su inscripción, su matrícula y su uniforme como cobros.
- Las mensualidades se generan solas cada periodo, con el precio promocional y luego el regular, sin duplicarse.
- Un cobro anulado no se borra y queda con su motivo.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| GET · POST | `/api/v1/tenants/{tenantId}/billing-concepts` | HU-04.01 |
| PATCH · DELETE | `/api/v1/tenants/{tenantId}/billing-concepts/{conceptId}` | HU-04.01 |
| GET · POST | `/api/v1/tenants/{tenantId}/enrollment-packages` | HU-04.02 |
| PATCH · DELETE | `/api/v1/tenants/{tenantId}/enrollment-packages/{packageId}` | HU-04.02 |
| POST | `/api/v1/tenants/{tenantId}/enrollments` | HU-04.03 |
| POST | `/api/v1/tenants/{tenantId}/enrollments/{enrollmentId}/charges` | HU-04.03 |
| GET | `/api/v1/tenants/{tenantId}/players/{playerId}/enrollment` | HU-04.03 |
| POST | `/api/v1/tenants/{tenantId}/enrollments/{enrollmentId}/charges/void` | HU-04.09 |
| POST | `/api/v1/tenants/{tenantId}/charges` | HU-04.04 |
| POST | `/api/v1/tenants/{tenantId}/charges/{chargeId}/void` | HU-04.06 |
| (job) | Generación de mensualidades (Hangfire) | HU-04.05 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| [HU-04.01](hu-04-01-manage-billing-concepts.md) | Configurar conceptos de cobro | MVP | S | EP-01 | Hecha |
| [HU-04.02](hu-04-02-manage-enrollment-packages.md) | Crear paquetes de inscripción | MVP | S | HU-04.01 | Hecha |
| [HU-04.03](hu-04-03-enroll-player.md) | Inscribir jugador con paquete o conceptos sueltos | MVP | M | HU-04.02, EP-02 | Hecha |
| [HU-04.09](hu-04-09-remove-enrollment-charges.md) | Quitar los cobros de una inscripción | MVP | S | HU-04.03 | Hecha |
| [HU-04.10](hu-04-10-enrollment-screens.md) | Pantallas de la inscripción en la ficha y filtro «Sin cobros» | MVP | M | HU-04.09, HU-02.15 | Hecha |
| [HU-04.11](hu-04-11-register-and-enroll.md) | Registrar e inscribir en una sola operación | MVP | M | HU-04.10, HU-02.23 | Hecha |
| [HU-04.12](hu-04-12-enrollment-adjustments.md) | Ajustes de la inscripción tras probarla en el celular | MVP | M | HU-04.11 | Hecha |
| [HU-04.04](hu-04-04-add-one-off-charge.md) | Agregar un cobro suelto | MVP | S | HU-04.01, EP-02 | Pendiente |
| [HU-04.06](hu-04-06-void-charge.md) | Anular un cobro | MVP | S | HU-04.04 | Pendiente |
| [HU-04.05](hu-04-05-generate-monthly-fees.md) | Generar las mensualidades del periodo | MVP | M | HU-04.03 | Pendiente |
| [HU-04.07](hu-04-07-pause-or-end-enrollment.md) | Pausar o finalizar una inscripción | Post-MVP | S | HU-04.05 | Pendiente |
| [HU-04.08](hu-04-08-sibling-discount-or-scholarship.md) | Descuento por hermanos o beca | Post-MVP | S | HU-04.03 | Pendiente |

Cada historia con criterios tiene su archivo en esta carpeta (enlazado en la tabla). El estado vive solo en esta tabla.
