# EP-05 — Pagos y estado de cuenta

**Estado:** Pendiente · **Prioridad:** MVP · **Esfuerzo:** 3 S + 3 M

**Descripción**
Registrar los pagos tal como ocurren (parciales, por cualquier acudiente vinculado) y saber quién debe.
- **Incluye:** pago con abonos, cobros pendientes, estado de cuenta, revertir pago, cambiar pagador, recaudo del mes en el inicio.
- **No incluye:** cartera por antigüedad (Post-MVP), pasarela de pagos.

**Criterios de aceptación**
- El pago de $100.000 de Andrés cubre la mensualidad de enero de Juan (PAID) y abona $40.000 al uniforme (PARTIAL, saldo $80.000).
- El estado de cuenta de María muestra lo de Juan y Sofía con total adeudado y vencido.
- Un pago revertido devuelve el saldo a sus cobros.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| POST | `/api/v1/tenants/{tenantId}/payments` | HU-05.01 |
| GET | `/api/v1/tenants/{tenantId}/payments/{paymentId}` | HU-05.01 |
| GET | `/api/v1/tenants/{tenantId}/charges` | HU-05.02 |
| GET | `/api/v1/tenants/{tenantId}/guardians/{guardianId}/account-statement` | HU-05.03 |
| POST | `/api/v1/tenants/{tenantId}/payments/{paymentId}/reverse` | HU-05.04 |
| PATCH | `/api/v1/tenants/{tenantId}/payments/{paymentId}/payer` | HU-05.05 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| [HU-05.01](hu-05-01-register-payment.md) | Registrar pago con abonos a uno o varios cobros | MVP | M | EP-04 | Pendiente |
| [HU-05.02](hu-05-02-list-pending-charges.md) | Consultar cobros pendientes | MVP | S | HU-05.01 | Pendiente |
| [HU-05.03](hu-05-03-guardian-account-statement.md) | Estado de cuenta del acudiente | MVP | M | HU-05.02 | Pendiente |
| [HU-05.04](hu-05-04-reverse-payment.md) | Revertir un pago | MVP | S | HU-05.01 | Pendiente |
| [HU-05.05](hu-05-05-change-payment-payer.md) | Cambiar el pagador de un pago | MVP | S | HU-05.01 | Pendiente |
| [HU-05.06](hu-05-06-aging-report.md) | Cartera por antigüedad | Post-MVP | S | HU-05.03 | Pendiente |
| [HU-05.07](hu-05-07-monthly-collections.md) | Recaudo del mes | MVP | M | HU-05.01, HU-05.02 | Pendiente |

Cada historia con criterios tiene su archivo en esta carpeta (enlazado en la tabla). El estado vive solo en esta tabla.
