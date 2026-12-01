# HU-06.04 Descargar la factura (PDF)
MVP · S · Depende de: HU-06.02

Épica: [EP-06](README.md) · Estado: ver la tabla de la épica

**Descripción:** como miembro, quiero descargar o compartir el PDF de la factura, para entregárselo al acudiente.

**Criterios de aceptación**
1. `[Int]` Dada una factura ISSUED, entonces devuelve una URL firmada y temporal al PDF.
2. `[Int]` Dada una factura que no está ISSUED, entonces responde 409 `INVOICE_NOT_ISSUED`.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/invoices/{invoiceId}/pdf` → 200 `{ url, expiresAt }`
- Errores: 404 · 409 `INVOICE_NOT_ISSUED`

**Notas técnicas:** PDF en Storage, carpeta del tenant (`IFileStorage`).
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `INVOICE_NOT_ISSUED`.
