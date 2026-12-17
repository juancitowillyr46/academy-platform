# Design: HU-05.08

## Context

Desde HU-05.01 y HU-05.04 el pago guarda número, saldos, total pendiente y los nombres de quien registró y revirtió. `tenant_legal_profiles` solo la leen OWNER y ADMIN (verificado en Supabase local: STAFF lee 0 filas). `tenant_branding.receipt_footer` la lee cualquier miembro. `IPdfGenerator` está en la tabla de puertos (3.3) pero no existe en código.

## Contrato

`GET /api/v1/tenants/{tenantId}/payments/{paymentId}/receipt` (OWNER, ADMIN, STAFF) → 200 `application/pdf`, `Content-Disposition: attachment; filename="recibo-000124.pdf"`.
Errores: 401 · 403 `INSUFFICIENT_ROLE` / `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND`.

## Decisions

- **Puerto con modelo neutro:** `IPdfGenerator.Render(PdfDocument)` en `Shared.Contracts`, con un modelo simple (encabezado, sello opcional, filas de etiqueta y valor, tabla de líneas, totales y pie). Billing arma el recibo con ese modelo y no conoce QuestPDF; el adaptador `Providers.Pdf` lo dibuja. Así se cumple la regla de puertos (los módulos no referencian `Providers.*`) y el mismo puerto sirve al comprobante de inscripción que viene después. Alternativa descartada: un puerto `IReceiptPdf` propio del recibo, que obliga a un adaptador por documento.
- **Se genera cada vez:** sin Storage ni `pdf_path` (decisión del 2026-12-16). Los datos que no deben cambiar ya están guardados en el pago, así que generar de nuevo da el mismo recibo.
- **Emisor del recibo:** función `receipt_issuer()` `security definer`, `stable`, `search_path = ''`, que lee `app.tenant_id`, exige `has_role(OWNER, ADMIN, STAFF)` y devuelve `display_name` (o `tenants.name`), `legal_name`, `tax_id_type`, `tax_id`, `tax_id_dv` y `receipt_footer`. Solo `grant execute` a `app_api`. Tenancy la expone por `Tenancy.Contracts`. Sin abrir la política de `tenant_legal_profiles`, que tiene más datos (dirección, correo, régimen).
- **Formato:** cultura `es-CO` y zona horaria de la academia (`tenants.timezone`, la misma que usa `IAcademyClock`), en una clase pura de Billing con su prueba unitaria. NIT como `901.234.567-7`.
- **Licencia de QuestPDF:** la Community es gratuita por debajo de un límite de ingresos anuales; se confirma antes de agregar el paquete y se anota en open-questions.md. Si no sirve, se cambia solo el adaptador.
- **Prueba del PDF:** las pruebas de integración extraen el texto del PDF para verificar los datos; no se compara la imagen.

## Risks / Trade-offs

- [El recibo no está revisado por un contador] → Dice «Este documento no es factura de venta»; la revisión queda en open-questions.md antes del piloto con datos reales.
- [Generar en cada pedido gasta CPU] → Un recibo es una página; volumen bajo.
