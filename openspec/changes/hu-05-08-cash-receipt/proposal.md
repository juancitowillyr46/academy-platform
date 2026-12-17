Historia: [docs/backlog/epic-05-payments/hu-05-08-cash-receipt.md](../../../docs/backlog/epic-05-payments/hu-05-08-cash-receipt.md)

# Proposal: HU-05.08 Recibo de caja en PDF

## Why

Mientras no hay factura electrónica, el acudiente necesita una constancia de lo que pagó. El celular la descarga y la comparte (HU-05.10).

## What Changes

- `GET /payments/{paymentId}/receipt`: PDF generado cada vez que se pide, sin guardarlo.
- Recibo normal (boceto 15c) y anulado (boceto 15f), con los datos guardados al pagar o revertir.
- Función de solo lectura para que cualquier miembro que maneja dinero obtenga el nombre, la razón social, el NIT y el pie de recibo de su academia.
- Primer adaptador de `IPdfGenerator` (QuestPDF).

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `payments`: recibo de caja.
- `database-rls`: datos del emisor del recibo para STAFF sin abrir `tenant_legal_profiles`.

## Impact

- `Shared.Contracts`: puerto `IPdfGenerator` con un modelo de documento neutro. Proyecto nuevo `Providers.Pdf` (QuestPDF), registrado en el host.
- Módulo `Billing`: slice `GetReceipt` y armado del recibo. `Tenancy.Contracts`: datos del emisor.
- Migración `AddReceiptIssuer`: función `receipt_issuer` en `database/functions/`.
- `openapi/v1.json` y `packages/api-client` regenerados.
- Docs: 3.3, open-questions.md (revisión del recibo por un contador, licencia de QuestPDF).
- **Delicada** (dinero y datos legales): revisión del Product Owner en el PR.
