# Tasks

## 1. Pruebas primero

- [x] 1.1 `[Int]` revertir con cobros PAID y PARTIAL, número conservado, dos veces (también a la vez) y sin motivo
- [x] 1.2 `[Int]` reversa y pago a la vez sobre el mismo cobro
- [x] 1.3 `[Int]` STAFF y VIEWER 403, otra academia 404, y las reglas de la base; filas en `docs/test-inventory.md`

## 2. Código

- [x] 2.1 Migración `AddPaymentReversal` y `guard_payment` en `database/`; pasa 1.3 en la base
- [x] 2.2 Slice `ReversePayment` y `reversal` en `GetPayment`; pasan las pruebas de 1

## 3. Cierre

- [x] 3.1 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; el CI de OpenAPI pasa
- [x] 3.2 Docs: 5.4 y 6.2; marcar Hecha en la tabla de EP-05
- [x] 3.3 Revisión de aislamiento (8 puntos) y `openspec validate --strict`
