# HU-05.01 Pagos solo en pesos enteros

Historia: docs/backlog/epic-05-payments/hu-05-01-register-payment.md (criterio 12)

## Why
Los precios ya van en pesos enteros y se decidió que los pagos seguirían la misma regla (docs/backlog/iterations.md), pero HU-05.01 no incluyó el criterio y la API acepta dos decimales. Además, el recibo escribe el valor en letras sin centavos, así que las letras y los números podrían no coincidir.

## What Changes
- `POST /payments` responde 400 `VALIDATION_ERROR` si el valor del pago o el de un abono trae centavos.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `payments`: los valores de un pago y de sus abonos van en pesos enteros.

## Impact
- Código: `RegisterPaymentValidator` (módulo Billing). Sin migración: la columna sigue siendo `numeric(12,2)`.
- Documentación: open-questions.md (se cierra «Centavos en los pagos») y test-inventory.md.
- Sin cambios en permisos ni aislamiento.
