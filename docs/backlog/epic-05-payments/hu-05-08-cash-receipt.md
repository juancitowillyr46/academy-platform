# HU-05.08 Recibo de caja en PDF
MVP · M · Depende de: HU-05.01, HU-05.04

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-05-08-cash-receipt

**Descripción:** como owner, admin o staff, quiero obtener el recibo de un pago en PDF, para entregárselo al acudiente como constancia mientras no hay factura electrónica.

**Criterios de aceptación**
1. `[Int]` Dado un pago, cuando pido su recibo, entonces responde un PDF con: nombre de la academia, razón social y NIT, «Recibo de caja N.º 000124», fecha elegida con la hora del registro, recibido de, medio de pago, referencia, valor recibido, cada abono con el jugador, el concepto y el saldo que le quedó, el total que quedaba pendiente, quién lo registró, el pie de recibo de la academia y «Este documento no es factura de venta.» (boceto 15c).
2. `[Int]` Dado un pago revertido, entonces el recibo dice «RECIBO ANULADO», la fecha, quién lo revirtió y el motivo, y no muestra el total pendiente (boceto 15f).
3. `[Int]` Dado el recibo de un pago, entonces los datos son los guardados al registrarlo: si después cambian un saldo o el nombre de quien lo registró, el recibo no cambia. La razón social, el NIT y el pie son los vigentes.
4. `[Int]` Dado un STAFF, entonces obtiene el recibo aunque no pueda leer los datos legales de la academia; dado un VIEWER, 403 `INSUFFICIENT_ROLE`; dado un pago de otra academia, 404.
5. `[Int]` Dada una academia sin datos legales, entonces el recibo sale sin la línea de razón social y NIT.
6. `[Unit]` Dados los valores y fechas, entonces se escriben como en la app: «$ 100.000», «05/12/2026, 7:10 p. m.» en la zona horaria de la academia y el número con 6 dígitos.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/payments/{paymentId}/receipt` → 200 `application/pdf`, archivo `recibo-000124.pdf`
- Errores: 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND`

**Notas técnicas:** el PDF se genera cada vez que se pide, sin guardarlo (no se usa Storage en este flujo). Puerto `IPdfGenerator` en `Shared.Contracts` con adaptador QuestPDF. Una función de solo lectura (`security definer`) da a cualquier miembro de la academia la razón social, el NIT y su dígito de verificación; el pie sale de `tenant_branding.receipt_footer`. El recibo no tiene valor fiscal: la revisión por un contador sigue pendiente (open-questions.md).
**Impacto en arquitectura:** primer adaptador de `IPdfGenerator` (QuestPDF; confirmar su licencia).
**Impacto en documentación:** [3.3](../../architecture.md) (adaptador de `IPdfGenerator`), [open-questions.md](../../open-questions.md) (revisión legal del recibo y licencia de QuestPDF).
