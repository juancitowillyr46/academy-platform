# Design: HU-05.08

## Context

Desde HU-05.01 y HU-05.04 el pago guarda número, saldos, total pendiente y los nombres de quien registró y revirtió. `tenant_legal_profiles` solo la leen OWNER y ADMIN (verificado en Supabase local: STAFF lee 0 filas). `tenant_branding.receipt_footer` la lee cualquier miembro. `IPdfGenerator` está en la tabla de puertos (3.3) pero no existe en código.

## Contrato

`GET /api/v1/tenants/{tenantId}/payments/{paymentId}/receipt` (OWNER, ADMIN, STAFF) → 200 `application/pdf`, `Content-Disposition: attachment; filename="receipt-RC-000124.pdf"`.
`GET /api/v1/tenants/{tenantId}/receipt-issuer` (OWNER, ADMIN, STAFF) → 200 `{ "displayName": "Academia Los Pumas", "legalName": "Club Deportivo Los Pumas", "taxId": "NIT 901.234.567-7", "footer": "Gracias por confiar en nosotros." }`.

Errores de las dos: 401 · 403 `INSUFFICIENT_ROLE` / `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` (solo el recibo) · 409 `LEGAL_PROFILE_REQUIRED`.

## Decisions

- **Puerto con modelo neutro:** `IPdfGenerator.Render(PdfDocument)` en `Shared.Contracts`, con un modelo simple (encabezado, sello opcional, filas de etiqueta y valor, tabla de líneas, totales y pie). Billing arma el recibo con ese modelo y no conoce QuestPDF; el adaptador `Providers.Pdf` lo dibuja. Así se cumple la regla de puertos (los módulos no referencian `Providers.*`) y el mismo puerto sirve al comprobante de inscripción que viene después. Alternativa descartada: un puerto `IReceiptPdf` propio del recibo, que obliga a un adaptador por documento.
- **Se genera cada vez:** sin Storage ni `pdf_path` (decisión del 2026-12-16). Los datos del pago que no deben cambiar ya están guardados en él. Los de la academia y el pagador son los vigentes: no se guarda copia del emisor en el pago (decisión A del 2026-12-16); si la academia cambia de dirección, un recibo reimpreso sale con la nueva. Alternativa descartada para el MVP: columnas con la copia del emisor en `payments`.
- **Emisor del recibo:** función `receipt_issuer()` `security definer`, `stable`, `search_path = ''`, que lee `app.tenant_id`, exige `has_role(OWNER, ADMIN, STAFF)` y devuelve `display_name` (o `tenants.name`), `legal_name`, `tax_id_type`, `tax_id`, `tax_id_dv`, `address`, `city_code`, `phone`, `email` y `receipt_footer`. Solo `grant execute` a `app_api`. Tenancy la expone por `Tenancy.Contracts`. Sin abrir la política de `tenant_legal_profiles`, que tiene más datos (régimen, contrato de transmisión, proveedor).
- **Sin datos legales (B2):** el pago no depende de ellos; el recibo y el emisor responden 409 `LEGAL_PROFILE_REQUIRED` cuando la función no devuelve fila. Como el recibo usa los datos legales vigentes, al completarlos sirven también los recibos anteriores. Se descartó bloquear el pago: STAFF no puede llenar los datos legales y el dinero quedaría sin anotar.
- **Emisor para la pantalla:** `GET /receipt-issuer` vive en Tenancy (dueño de esos datos) y usa la misma función; el celular lo pide una vez y lo guarda en caché. Así `GET /payments/{id}` no repite estos datos en cada pago.
- **Contenido (boceto 15g):** carta; encabezado con academia, razón social, NIT, dirección, municipio, teléfono y correo; recibido de con «CC 52123456» (documento de `people`, por `People.Contracts`; si falta, solo el nombre); valor en letras y en números; tabla jugador, concepto, abono y saldo; total, total pendiente, registrado por, pie y «Este documento no es factura de venta.». Sin logo: la subida del logo es HU-08.01 (Post-MVP, Storage apagado), que agrega el logo arriba a la izquierda del recibo.
- **Municipios:** `Tenancy` tiene la lista DIVIPOLA (código → nombre) generada de la misma fuente que `packages/domain/src/municipalities/divipola.ts`; una prueba unitaria compara las dos listas para que no se separen. El nombre sale en `Tenancy.Contracts`, no se agrega una tabla. `SaveLegalProfileValidator` usa la misma lista: un código que no existe responde 400 (hoy solo exige 5 dígitos). Alternativa descartada: guardar el nombre que manda el celular, sin verificar.
- **Valor en letras:** clase pura de Billing, en mayúsculas y sin centavos («CIEN MIL PESOS M/CTE», moneda corriente), hasta 999.999.999.
- **Formato:** cultura `es-CO` y zona horaria de la academia (`tenants.timezone`, la misma que usa `IAcademyClock`), en una clase pura de Billing con su prueba unitaria. NIT como `901.234.567-7`.
- **Licencia de QuestPDF:** la Community es gratuita por debajo de un límite de ingresos anuales; se confirma antes de agregar el paquete y se anota en open-questions.md. Si no sirve, se cambia solo el adaptador.
- **Prueba del PDF:** las pruebas de integración extraen el texto del PDF para verificar los datos; no se compara la imagen.

## Risks / Trade-offs

- [El recibo no está revisado por un contador] → Dice «Este documento no es factura de venta»; la revisión queda en open-questions.md antes del piloto con datos reales.
- [Generar en cada pedido gasta CPU] → Un recibo es una página; volumen bajo.
