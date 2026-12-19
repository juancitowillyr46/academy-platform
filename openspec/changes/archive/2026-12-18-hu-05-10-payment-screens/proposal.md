Historia: [docs/backlog/epic-05-payments/hu-05-10-payment-screens.md](../../../docs/backlog/epic-05-payments/hu-05-10-payment-screens.md)

# Proposal: HU-05.10 Pantallas de registrar pago, recibo y reversa

## Why

Registrar el pago en el momento en que llega, compartir el recibo y corregir un error, desde el celular (bocetos 15 a 15f).

## What Changes

- «Registrar pago» en las fichas del jugador y del acudiente, y abrir un pago desde las listas de HU-05.09.
- Registrar pago con reparto propuesto de la deuda más vieja a la más nueva y «Repartir de otra forma».
- Envío seguro ante doble toque o corte de red (`Idempotency-Key` estable por intento).
- Recibo en pantalla y «Compartir recibo» con el PDF.
- Detalle del pago y reversa con motivo, solo owner y admin.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `mobile-billing`: registrar, compartir y revertir pagos.

## Impact

- `packages/domain`: regla del reparto propuesto, con pruebas.
- `apps/mobile`: `features/billing` (pantallas y mutaciones), rutas de pago, recibo y detalle.
- Dependencias nuevas: `expo-file-system` y `expo-sharing` (con `npx expo install`).
