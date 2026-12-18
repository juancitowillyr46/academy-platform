# Tasks

## 1. Pruebas primero

- [x] 1.1 `[Int]` `GET /charges` con filtros y estados, y vencido con la fecha de la academia
- [x] 1.2 `[Int]` saldo de la ficha (ADMIN y VIEWER), resumen de la academia y vencidos por acudiente en orden
- [x] 1.3 `[Int]` pagos del día con revertido, resumen del día y pagos de un jugador con lo aplicado
- [x] 1.4 `[Int]` VIEWER 403 y filtros de otra academia 404; filas en `docs/test-inventory.md`

## 2. Código

- [x] 2.1 Migración `AddChargeBalances` (vista en `database/views/` e índice); la vista responde con la RLS de `charges`
- [x] 2.2 Slices de cobros y `IPlayerCharges.BalanceAsync` con `GetPlayer`; pasan 1.1, 1.2 y 1.4
- [x] 2.3 Slices de pagos; pasan 1.3 y 1.4

## 3. Cierre

- [x] 3.1 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; el CI de OpenAPI pasa
- [x] 3.2 Docs: 5.7 y nota de HU-02.08; marcar Hecha en la tabla de EP-05
- [x] 3.3 Revisión de aislamiento (8 puntos) y `openspec validate --strict`
