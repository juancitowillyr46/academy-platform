# EP-06 — Facturación electrónica

**Estado:** Pendiente · **Prioridad:** MVP (proveedor falso primero) · **Esfuerzo:** 2 S + 2 M

**Descripción**
Que cada pago genere su factura electrónica a través de un proveedor autorizado.
- **Incluye:** configurar proveedor, emitir al confirmar el pago, reintentos, PDF.
- **No incluye:** nota crédito (Futuro).

**Criterios de aceptación**
- Un pago confirmado produce una factura ISSUED con el proveedor falso, a nombre del pagador y con solo los conceptos pagados.
- Una factura rechazada se puede reintentar.
- Las credenciales del proveedor nunca están en la base ni en el repositorio.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| PUT | `/api/v1/tenants/{tenantId}/invoicing-settings` | HU-06.01 |
| GET | `/api/v1/tenants/{tenantId}/payments/{paymentId}/invoice` | HU-06.02 |
| POST | `/api/v1/tenants/{tenantId}/invoices/{invoiceId}/retry` | HU-06.03 |
| GET | `/api/v1/tenants/{tenantId}/invoices/{invoiceId}/pdf` | HU-06.04 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| [HU-06.01](hu-06-01-configure-invoicing-provider.md) | Configurar el proveedor de facturación | MVP | S | HU-01.07 | Pendiente |
| [HU-06.02](hu-06-02-issue-invoice-on-payment.md) | Emitir factura al confirmar un pago | MVP | M | HU-06.01, HU-05.01 | Pendiente |
| [HU-06.03](hu-06-03-retry-failed-invoices.md) | Reintentar facturas rechazadas o fallidas | MVP | M | HU-06.02 | Pendiente |
| [HU-06.04](hu-06-04-download-invoice-pdf.md) | Descargar la factura (PDF) | MVP | S | HU-06.02 | Pendiente |
| [HU-06.05](hu-06-05-credit-note.md) | Nota crédito | Futuro | — | HU-06.02 | Pendiente |

Cada historia con criterios tiene su archivo en esta carpeta (enlazado en la tabla). El estado vive solo en esta tabla.
