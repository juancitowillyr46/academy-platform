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
| HU-06.01 | Configurar el proveedor de facturación | MVP | S | HU-01.07 | Pendiente |
| HU-06.02 | Emitir factura al confirmar un pago | MVP | M | HU-06.01, HU-05.01 | Pendiente |
| HU-06.03 | Reintentar facturas rechazadas o fallidas | MVP | M | HU-06.02 | Pendiente |
| HU-06.04 | Descargar la factura (PDF) | MVP | S | HU-06.02 | Pendiente |
| HU-06.05 | Nota crédito | Futuro | — | HU-06.02 | Pendiente |

## HU-06.01 Configurar el proveedor de facturación
MVP · S · Depende de: HU-01.07 · Pendiente

**Descripción:** como owner, quiero configurar mi proveedor de facturación, para que los pagos se facturen solos.

**Criterios de aceptación**
1. `[Int]` Dado un proveedor y sus credenciales, cuando guardo, entonces las credenciales van a Vault y en la base queda solo la referencia → 200.
2. `[Int]` Dados datos legales incompletos (HU-01.07), entonces responde 409 `LEGAL_PROFILE_INCOMPLETE`.
3. `[Int]` Dada una consulta de la configuración, entonces nunca devuelve las credenciales.

**Contrato**
- `PUT /api/v1/tenants/{tenantId}/invoicing-settings` → 200 · `GET` → 200 `{ provider, isConfigured }`
- Petición: `{ provider, credentials: { ... } }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 409 `LEGAL_PROFILE_INCOMPLETE`

**Impacto en arquitectura:** primer uso de Vault desde `Providers.Supabase`.
**Impacto en documentación:** catálogo de errores ([6.2](../conventions.md#62-api-rest)): `LEGAL_PROFILE_INCOMPLETE`.

## HU-06.02 Emitir factura al confirmar un pago
MVP · M · Depende de: HU-06.01, HU-05.01 · Pendiente

**Descripción:** como academia, quiero que cada pago confirmado se facture solo, para cumplir con la DIAN sin trabajo manual.

**Criterios de aceptación**
1. `[Int]` Dado un pago confirmado, entonces se registra la emisión en el outbox en la misma transacción y la factura queda PENDING.
2. `[Int]` Dado el job de emisión con el proveedor falso, entonces la factura pasa a ISSUED con número y CUFE, o a REJECTED con el mensaje de error.
3. `[Unit]` Dado un pago repartido, entonces la factura incluye solo los conceptos pagados y va a nombre del pagador (o de sus datos de factura si existen).

**Contrato**
- `GET /api/v1/tenants/{tenantId}/payments/{paymentId}/invoice` → 200 `{ id, status, number, cufe, issuedAt, errorMessage }` · 404 si no hay factura
- La respuesta de `POST /payments` incluye `invoiceStatus`.

**Notas técnicas:** puerto `IInvoiceProvider`; primero el proveedor falso, luego el real con su sandbox.
**Impacto en arquitectura:** primer uso del outbox y del puerto `IInvoiceProvider`.
**Impacto en documentación:** —

## HU-06.03 Reintentar facturas rechazadas o fallidas
MVP · M · Depende de: HU-06.02 · Pendiente

**Descripción:** como owner, quiero que las facturas fallidas se reintenten, para no perder ninguna.

**Criterios de aceptación**
1. `[Int]` Dado un error temporal del proveedor, entonces el job reintenta con un límite y espera creciente.
2. `[Int]` Dada una factura REJECTED, cuando el owner la reintenta, entonces vuelve a PENDING y se encola.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/invoices/{invoiceId}/retry` → 202
- `GET /api/v1/tenants/{tenantId}/invoices?status=REJECTED` → 200, lista paginada
- Errores: 409 `INVOICE_NOT_RETRYABLE`

**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../conventions.md#62-api-rest)): `INVOICE_NOT_RETRYABLE`.

## HU-06.04 Descargar la factura (PDF)
MVP · S · Depende de: HU-06.02 · Pendiente

**Descripción:** como miembro, quiero descargar o compartir el PDF de la factura, para entregárselo al acudiente.

**Criterios de aceptación**
1. `[Int]` Dada una factura ISSUED, entonces devuelve una URL firmada y temporal al PDF.
2. `[Int]` Dada una factura que no está ISSUED, entonces responde 409 `INVOICE_NOT_ISSUED`.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/invoices/{invoiceId}/pdf` → 200 `{ url, expiresAt }`
- Errores: 404 · 409 `INVOICE_NOT_ISSUED`

**Notas técnicas:** PDF en Storage, carpeta del tenant (`IFileStorage`).
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../conventions.md#62-api-rest)): `INVOICE_NOT_ISSUED`.

## HU-06.05 Nota crédito
Futuro · — · Depende de: HU-06.02 · Pendiente — *por refinar*

**Descripción:** anular contablemente una factura emitida (necesario para revertir pagos ya facturados).
