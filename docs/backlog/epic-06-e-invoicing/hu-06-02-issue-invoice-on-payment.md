# HU-06.02 Emitir factura al confirmar un pago
MVP · M · Depende de: HU-06.01, HU-05.01

Épica: [EP-06](README.md) · Estado: ver la tabla de la épica

**Descripción:** como academia, quiero que cada pago confirmado se facture solo, para cumplir con la DIAN sin trabajo manual.

**Criterios de aceptación**
1. `[Int]` Dado un pago confirmado, entonces se registra la emisión en el outbox en la misma transacción y la factura queda PENDING.
2. `[Int]` Dado el job de emisión con el proveedor falso, entonces la factura pasa a ISSUED con número y CUFE, o a REJECTED con el mensaje de error.
3. `[Unit]` Dado un pago repartido, entonces la factura incluye solo los conceptos pagados y va a nombre del pagador (o de sus datos de factura si existen).
4. `[Int]` Dado un pago con factura PENDING o ISSUED, cuando lo revierto (HU-05.04), entonces responde 409 `PAYMENT_ALREADY_INVOICED` (requeriría nota crédito).

**Contrato**
- `GET /api/v1/tenants/{tenantId}/payments/{paymentId}/invoice` → 200 `{ id, status, number, cufe, issuedAt, errorMessage }` · 404 si no hay factura
- La respuesta de `POST /payments` y de `GET /payments/{paymentId}` incluye `invoiceStatus`.
- `POST /payments/{paymentId}/reverse` agrega el error 409 `PAYMENT_ALREADY_INVOICED`.

**Notas técnicas:** puerto `IInvoiceProvider`; primero el proveedor falso, luego el real con su sandbox.
**Impacto en arquitectura:** primer uso del outbox y del puerto `IInvoiceProvider`.
**Impacto en documentación:** —
