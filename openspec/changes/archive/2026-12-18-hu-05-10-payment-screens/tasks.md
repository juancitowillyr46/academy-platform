# Tasks

## 1. Antes de empezar

- [x] 1.1 `npx expo install expo-file-system expo-sharing` y prueba de descargar y compartir un PDF en Expo Go (pasó en iPhone el 2026-12-17; en Android no se ha probado)

## 2. Pruebas primero

- [x] 2.1 `[Unit]` reparto propuesto y validación del reparto manual (`apps/mobile/__tests__/payment-allocation.test.ts`, la regla en `packages/domain`); pasan con el `jest` del móvil

## 3. Código

- [x] 3.1 Reglas de reparto en `packages/domain`; pasan las pruebas de 2.1
- [x] 3.2 «Registrar pago» en las dos fichas, la pantalla, el pagador y «Repartir de otra forma»
- [x] 3.3 Envío con `Idempotency-Key`, recibo en pantalla y «Compartir recibo»
- [x] 3.4 Detalle del pago, abierto desde las tres listas de pagos, y reversa; `pnpm typecheck` y `pnpm lint` pasan

## 4. Cierre

- [x] 4.1 Revisión en el celular de los criterios `[M]` por el Product Owner
- [x] 4.2 Marcar Hecha en la tabla de EP-05 y `openspec validate --strict`
