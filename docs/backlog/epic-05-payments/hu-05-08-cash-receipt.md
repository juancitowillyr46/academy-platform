# HU-05.08 Recibo de caja en PDF
MVP · M · Depende de: HU-05.01, HU-05.04

Épica: [EP-05](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/payments

**Descripción:** como owner, admin o staff, quiero obtener el recibo de un pago en PDF, para entregárselo al acudiente como constancia mientras no hay factura electrónica.

**Criterios de aceptación**
1. `[Int]` Dado un pago, cuando pido su recibo, entonces responde un PDF tamaño carta con: nombre de la academia, razón social, NIT, dirección, municipio, teléfono y correo, «Recibo de caja N.º RC-000124», fecha elegida con la hora del registro, recibido de con su documento («Laura Ríos · CC 52123456»), el valor en letras y en números, medio de pago, referencia, cada abono con el jugador, el concepto y el saldo que le quedó, el total que quedaba pendiente, quién lo registró, el pie de recibo de la academia y «Este documento no es factura de venta.» (boceto 15g).
2. `[Int]` Dado un pago revertido, entonces el recibo dice «RECIBO ANULADO», la fecha, quién lo revirtió y el motivo, y no muestra el total pendiente (bocetos 15f y 15g).
3. `[Int]` Dado el recibo de un pago, entonces los datos son los guardados al registrarlo: si después cambian un saldo o el nombre de quien lo registró, el recibo no cambia. Los datos de la academia (razón social, NIT, dirección, contacto y pie) y el nombre y documento del pagador son los vigentes: no se guarda una copia del emisor en el pago.
4. `[Int]` Dado un STAFF, entonces obtiene el recibo aunque no pueda leer los datos legales de la academia; dado un VIEWER, 403 `INSUFFICIENT_ROLE`; dado un pago de otra academia, 404.
5. `[Int]` Dada una academia sin datos legales, entonces el pago se registra igual, pero pedir su recibo o los datos del emisor responde 409 `LEGAL_PROFILE_REQUIRED`; cuando el owner los completa, los recibos de todos los pagos, también los anteriores, se pueden obtener.
6. `[Int]` Dado el emisor del recibo, entonces cualquier owner, admin o staff obtiene el nombre de la academia, la razón social, el NIT y el pie, para mostrar el recibo en pantalla; VIEWER recibe 403.
7. `[Unit]` Dados los valores y fechas, entonces se escriben como en la app: «$ 100.000», «05/12/2026, 7:10 p. m.» en la zona horaria de la academia el número como «RC-000124» (prefijo fijo RC y 6 dígitos), el valor en letras en mayúsculas como «CIEN MIL PESOS M/CTE» (moneda corriente, sin centavos) y el municipio con su nombre DANE («66001» → «Pereira»); al guardar los datos legales, un código DANE que no existe responde 400.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/payments/{paymentId}/receipt` → 200 `application/pdf`, archivo `receipt-RC-000124.pdf`
- `GET /api/v1/tenants/{tenantId}/receipt-issuer` → 200 `{ displayName, legalName, taxId, footer }` (`taxId` ya escrito: «NIT 901.234.567-7»)
- Errores: 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND` · 409 `LEGAL_PROFILE_REQUIRED`

**Notas técnicas:** el PDF se genera cada vez que se pide, sin guardarlo (no se usa Storage en este flujo). Puerto `IPdfGenerator` en `Shared.Contracts` con adaptador QuestPDF. Una función de solo lectura (`security definer`) da a owner, admin y staff la razón social, el NIT con su dígito de verificación, la dirección, el municipio, el teléfono y el correo (no el régimen ni los datos del contrato de transmisión); el pie sale de `tenant_branding.receipt_footer`. La API necesita los nombres de los municipios: una lista DIVIPOLA en Tenancy, de la misma fuente que la de `packages/domain`; con ella, guardar los datos legales también rechaza códigos que no existen (hoy acepta cualquier número de 5 dígitos). Sin logo: llega con HU-08.01, que lo agrega al recibo (decisión del 2026-12-16). Formato aprobado el 2026-12-16 (boceto 15g). El recibo no tiene valor fiscal: la revisión por un contador sigue pendiente (open-questions.md).
**Impacto en arquitectura:** primer adaptador de `IPdfGenerator` (QuestPDF, licencia Community confirmada el 2026-12-18, ADR 0037).
**Impacto en documentación:** [3.1 y 3.3](../../architecture.md) (QuestPDF: versión, uso y licencia; adaptador de `IPdfGenerator`), [5.4](../../data-model.md#54-diccionario-de-datos) (`city_code`: código DANE que existe, lista en la API), [6.2](../../conventions.md#62-api-rest) (`LEGAL_PROFILE_REQUIRED`), [open-questions.md](../../open-questions.md) (revisión legal del recibo y licencia de QuestPDF).
