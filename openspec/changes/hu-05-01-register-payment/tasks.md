# Tasks

## 1. Pruebas primero

- [x] 1.1 `[Unit]` estado del cobro según sus abonos y validador de la petición (suma, llave, fecha, medio); pasan con `dotnet test`
- [x] 1.2 `[Int]` registrar con abono parcial y completo de hermanos, pagador no vinculado, reglas del reparto, llave repetida (también a la vez) y con otra petición
- [x] 1.3 `[Int]` dos pagos a la vez sobre el mismo cobro; 10 números de recibo a la vez y otra academia desde 1; datos guardados para el recibo
- [x] 1.4 `[Int]` roles en la API, RLS en la base (VIEWER, STAFF y VOID, cambios y borrados), aislamiento y acudiente con pagos; filas en `docs/test-inventory.md`

## 2. Código

- [x] 2.1 Migración `AddPayments`: tablas, índices, políticas, `guard_payment`, `charges_update` y `guard_charge` en `database/`; la prueba de RLS pasa
- [x] 2.2 Entidades, `ChargeBalance` y `Charge.HasPayments` con abonos; métodos nuevos de `People.Contracts`, `Tenancy.Contracts` e `IPlayerCharges.PayersAmongAsync`
- [x] 2.3 Slices `RegisterPayment` y `GetPayment`; borrado de acudiente con `PayersAmongAsync`; pasan las pruebas de 1

## 3. Cierre

- [x] 3.1 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; el CI de OpenAPI pasa
- [x] 3.2 Docs: 5.4, 5.5, 6.2 (`IDEMPOTENCY_KEY_REUSED`), open-questions.md; marcar Hecha en la tabla de EP-05
- [x] 3.3 Revisión de aislamiento (8 puntos) y `openspec validate --strict`
