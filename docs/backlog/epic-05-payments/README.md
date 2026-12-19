# EP-05 — Pagos y estado de cuenta

**Estado:** Pendiente · **Prioridad:** MVP · **Esfuerzo:** 3 S + 7 M

**Descripción**
Registrar los pagos tal como ocurren (parciales, por cualquier acudiente vinculado) y saber quién debe.
- **Incluye:** pago con abonos (también de hermanos), recibo de caja en PDF, cobros y pagos, estado de cuenta, revertir pago, pantallas del celular, recaudo del mes en el inicio.
- **No incluye:** cambiar el pagador y cartera por antigüedad (Post-MVP), saldo a favor, foto del comprobante, pasarela de pagos.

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
| GET | `/api/v1/tenants/{tenantId}/charges/summary` | HU-05.02 |
| GET | `/api/v1/tenants/{tenantId}/charges/overdue-by-guardian` | HU-05.02 |
| GET | `/api/v1/tenants/{tenantId}/payments` | HU-05.02 |
| GET | `/api/v1/tenants/{tenantId}/payments/summary` | HU-05.02 |
| GET | `/api/v1/tenants/{tenantId}/payments/monthly-summary` | HU-05.07 |
| GET | `/api/v1/tenants/{tenantId}/players/summary` | HU-05.07 |
| GET | `/api/v1/tenants/{tenantId}/guardians/{guardianId}/account-statement` | HU-05.03 |
| POST | `/api/v1/tenants/{tenantId}/payments/{paymentId}/reverse` | HU-05.04 |
| GET | `/api/v1/tenants/{tenantId}/payments/{paymentId}/receipt` | HU-05.08 |
| GET | `/api/v1/tenants/{tenantId}/receipt-issuer` | HU-05.08 |
| PATCH | `/api/v1/tenants/{tenantId}/payments/{paymentId}/payer` | HU-05.05 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| [HU-05.01](hu-05-01-register-payment.md) | Registrar pago con abonos a uno o varios cobros | MVP | M | HU-04.03, HU-04.09 | Hecha |
| [HU-05.02](hu-05-02-list-pending-charges.md) | Consultar cobros y pagos | MVP | M | HU-05.01 | Hecha |
| [HU-05.03](hu-05-03-guardian-account-statement.md) | Estado de cuenta del acudiente | MVP | M | HU-05.02 | Hecha |
| [HU-05.04](hu-05-04-reverse-payment.md) | Revertir un pago | MVP | S | HU-05.01 | Hecha |
| [HU-05.05](hu-05-05-change-payment-payer.md) | Cambiar el pagador de un pago | Post-MVP | S | HU-05.01 | Pendiente |
| [HU-05.06](hu-05-06-aging-report.md) | Cartera por antigüedad | Post-MVP | S | HU-05.03 | Pendiente |
| [HU-05.07](hu-05-07-monthly-collections.md) | Recaudo del mes | MVP | M | HU-05.01, HU-05.02 | Hecha |
| [HU-05.08](hu-05-08-cash-receipt.md) | Recibo de caja en PDF | MVP | M | HU-05.01, HU-05.04 | Hecha |
| [HU-05.09](hu-05-09-charges-screens.md) | Pantallas de cobros, movimientos y estado de cuenta | MVP | M | HU-05.02, HU-05.03, HU-04.10 | Hecha |
| [HU-05.10](hu-05-10-payment-screens.md) | Pantallas de registrar pago, recibo y reversa | MVP | M | HU-05.01, HU-05.04, HU-05.08, HU-05.09 | Hecha |

Cada historia con criterios tiene su archivo en esta carpeta (enlazado en la tabla). El estado vive solo en esta tabla.
