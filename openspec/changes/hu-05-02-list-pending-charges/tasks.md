# Tasks

## 1. Pruebas primero

- [ ] 1.1 `[Int]` `GET /charges` con filtros y estados, y vencido con la fecha de la academia
- [ ] 1.2 `[Int]` saldo de la ficha (ADMIN y VIEWER), resumen de la academia y vencidos por acudiente en orden
- [ ] 1.3 `[Int]` pagos del día con revertido, resumen del día y pagos de un jugador con lo aplicado
- [ ] 1.4 `[Int]` VIEWER 403 y filtros de otra academia 404; filas en `docs/test-inventory.md`

## 2. Código

- [ ] 2.1 Migración `AddChargeBalances` (vista en `database/views/` e índice); la vista responde con la RLS de `charges`
- [ ] 2.2 Slices de cobros y `IPlayerCharges.BalanceAsync` con `GetPlayer`; pasan 1.1, 1.2 y 1.4
- [ ] 2.3 Slices de pagos; pasan 1.3 y 1.4

## 3. Cierre

- [ ] 3.1 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; el CI de OpenAPI pasa
- [ ] 3.2 Docs: 5.7 y nota de HU-02.08; marcar Hecha en la tabla de EP-05
- [ ] 3.3 Revisión de aislamiento (8 puntos) y `openspec validate --strict`
