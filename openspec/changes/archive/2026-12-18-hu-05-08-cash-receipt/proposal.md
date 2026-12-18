Historia: [docs/backlog/epic-05-payments/hu-05-08-cash-receipt.md](../../../docs/backlog/epic-05-payments/hu-05-08-cash-receipt.md)

# Proposal: HU-05.08 Recibo de caja en PDF

## Why

Mientras no hay factura electrónica, el acudiente necesita una constancia de lo que pagó. El celular la descarga y la comparte (HU-05.10).

## What Changes

- `GET /payments/{paymentId}/receipt`: PDF generado cada vez que se pide, sin guardarlo.
- Recibo normal (boceto 15c) y anulado (boceto 15f), con los datos guardados al pagar o revertir.
- `GET /receipt-issuer`: nombre, razón social, NIT y pie para el recibo en pantalla, con una función de solo lectura que STAFF puede usar.
- Sin datos legales, el pago se registra pero el recibo responde 409 `LEGAL_PROFILE_REQUIRED` (opción B2, 2026-12-17).
- Primer adaptador de `IPdfGenerator` (QuestPDF).

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `payments`: recibo de caja.
- `database-rls`: datos del emisor del recibo para STAFF sin abrir `tenant_legal_profiles`.

## Impact

- `Shared.Contracts`: puerto `IPdfGenerator` con un modelo de documento neutro. Proyecto nuevo `Providers.Pdf` (QuestPDF), registrado en el host.
- Módulo `Billing`: slice `GetReceipt` y armado del recibo. Módulo `Tenancy`: slice `GetReceiptIssuer` y datos del emisor en `Tenancy.Contracts`.
- Migración `AddReceiptIssuer`: función `receipt_issuer` en `database/functions/`.
- `openapi/v1.json` y `packages/api-client` regenerados.
- Docs: 3.3, 6.2 (`LEGAL_PROFILE_REQUIRED`), open-questions.md (revisión del recibo por un contador, licencia de QuestPDF).
- **Delicada** (dinero y datos legales): revisión del Product Owner en el PR.
