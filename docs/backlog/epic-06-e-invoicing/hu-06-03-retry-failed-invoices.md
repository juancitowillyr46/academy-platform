# HU-06.03 Reintentar facturas rechazadas o fallidas
MVP · M · Depende de: HU-06.02

Épica: [EP-06](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner, quiero que las facturas fallidas se reintenten, para no perder ninguna.

**Criterios de aceptación**
1. `[Int]` Dado un error temporal del proveedor, entonces el job reintenta con un límite y espera creciente.
2. `[Int]` Dada una factura REJECTED, cuando el owner la reintenta, entonces vuelve a PENDING y se encola.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/invoices/{invoiceId}/retry` → 202
- `GET /api/v1/tenants/{tenantId}/invoices?status=REJECTED` → 200, lista paginada
- Errores: 409 `INVOICE_NOT_RETRYABLE`

**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `INVOICE_NOT_RETRYABLE`.
