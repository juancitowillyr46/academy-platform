## 1. Pruebas primero

- [x] 1.1 `[Unit]` Mensaje por `code` y genérico con `traceId`: falla antes del código
- [x] 1.2 `[Unit]` Errores de validación en los campos: falla antes del código
- [x] 1.3 `[Unit]` 401 llama al cierre de sesión registrado: falla antes del código

## 2. Código

- [x] 2.1 `packages/domain/src/errors/`: catálogo, `toUserMessage` y `fieldErrors`; pasan 1.1 y 1.2 (parte de dominio)
- [x] 2.2 `react-hook-form` y `shared/errors/apply-field-errors.ts`; pasa 1.2
- [x] 2.3 `onUnauthorized` en `shared/api/client.ts`; pasa 1.3

## 3. Cierre

- [x] 3.1 Aplicar los impactos en `docs/` (3.8); marcar HU-10.04 como Hecha; nota en `iterations.md`
- [x] 3.2 `openspec validate --strict`; typecheck, lint y tests del móvil en verde; CI `mobile.yml` en verde
