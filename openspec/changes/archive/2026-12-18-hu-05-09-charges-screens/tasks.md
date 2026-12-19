# Tasks

## 1. Pruebas primero

- [x] 1.1 `[Int]` `today` del resumen, orden `newestFirst` entre páginas y `responsibleGuardianId` tras cambiar el principal (`ChargeQueriesTests`)
- [x] 1.2 `[Unit]` textos de vencidos, días y valor abreviado (`apps/mobile/__tests__/overdue-text.test.ts`)
- [x] 1.3 Filas de las pruebas nuevas en `docs/test-inventory.md`

## 2. API

- [x] 2.1 `today`, `newestFirst` y `responsibleGuardianId`; pasan las pruebas de 1.1
- [x] 2.2 Regenerar `v1.json` y `packages/api-client`

## 3. Móvil

- [x] 3.1 `handlesMoney`, `shortMoneyText`, textos y consultas de `features/billing`; pasan las pruebas de 1.2
- [x] 3.2 Pestaña «Cobros» con «Vencidos» y «Pagos de hoy», oculta para VIEWER
- [x] 3.3 Saldo en la ficha del jugador y pantalla de movimientos
- [x] 3.4 Sección de cuenta en la ficha del acudiente; `pnpm typecheck`, `pnpm lint` y `pnpm test` pasan

## 4. Cierre

- [x] 4.1 Revisión de aislamiento de la rama (8 puntos) y suite completa de la API
- [x] 4.2 Revisión en el celular de los criterios `[M]` por el Product Owner
- [x] 4.3 Marcar Hecha en la tabla de EP-05 y `openspec validate --strict`
