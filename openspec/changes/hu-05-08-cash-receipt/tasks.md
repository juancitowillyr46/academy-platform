# Tasks

## 1. Antes de empezar

- [ ] 1.1 Confirmar la licencia de QuestPDF para este uso y anotarla en open-questions.md; si no sirve, parar y avisar

## 2. Pruebas primero

- [ ] 2.1 `[Unit]` formato de valores, fechas, número, valor en letras y municipio; lista DIVIPOLA igual a la de `packages/domain`; el validador de datos legales rechaza un código que no existe
- [ ] 2.2 `[Int]` recibo normal y anulado (texto del PDF), datos guardados y vigentes, academia sin datos legales (409 y después 200), emisor
- [ ] 2.3 `[Int]` STAFF con razón social, VIEWER 403, otra academia 404, y `receipt_issuer` en la base; filas en `docs/test-inventory.md`

## 3. Código

- [ ] 3.1 Migración `AddReceiptIssuer` con la función en `database/functions/`; pasa su prueba en la base
- [ ] 3.2 Puerto `IPdfGenerator`, proyecto `Providers.Pdf` y registro en el host; las pruebas de arquitectura pasan
- [ ] 3.3 Slices `GetReceipt` (Billing) y `GetReceiptIssuer` (Tenancy), datos del emisor y nombre del municipio en `Tenancy.Contracts`, documento del pagador por `People.Contracts`; pasan las pruebas de 2

## 4. Cierre

- [ ] 4.1 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; el CI de OpenAPI pasa
- [ ] 4.2 Docs: 3.3, 6.2 y open-questions.md; marcar Hecha en la tabla de EP-05
- [ ] 4.3 Revisión de aislamiento (8 puntos) y `openspec validate --strict`
