# Tasks

## 1. API: recaudo del mes

- [x] 1.1 `[Int]` Pruebas de los 6 escenarios de `payments` en `MonthlySummaryTests`, que fallan por falta del endpoint, con sus filas en `docs/test-inventory.md`
- [x] 1.2 `GetMonthlySummary` en Billing; pasan las pruebas de 1.1

## 2. API: resumen de jugadores

- [x] 2.1 `[Int]` Pruebas de los 4 escenarios de `players` en `PlayersSummaryTests`, con sus filas en `docs/test-inventory.md`
- [x] 2.2 `PlayersWithOverdueChargesAsync` en `Billing.Contracts` y `GetPlayersSummary` en People; pasan las pruebas de 2.1 y las de arquitectura
- [x] 2.3 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; la prueba del contrato pasa

## 3. Móvil: inicio

- [x] 3.1 `[Unit]` Porcentaje en `apps/mobile/__tests__/collections.test.ts`, con su fila en `docs/test-inventory.md`
- [x] 3.2 `seesCollections`, `collections.ts` y la consulta del inicio; pasa la prueba de 3.1
- [x] 3.3 Inicio por rol según los bocetos 3, 3b y 3c; pasan `typecheck`, `lint` y `test`
- [x] 3.4 `architecture.md` y `conventions.md` según el impacto de la historia

## 4. Comprobación final

- [x] 4.1 Suite completa de la API, `dotnet format` y revisión de aislamiento de la rama (8 puntos)
- [x] 4.2 El Product Owner revisa en el celular los criterios `[M]` 9, 10 y 11
- [x] 4.3 Marcar Hecha en la tabla de EP-05 y en `iterations.md`; `openspec validate --strict` pasa

## Workflow follow-up

- En la historia, `Cambio:` pasa a `Spec:` y el cambio se archiva como último commit del PR.
- El PR pide la revisión del Product Owner: toca dinero y permisos.
