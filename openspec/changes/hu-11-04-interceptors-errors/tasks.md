Quién: **Codex**.

## 1. Pruebas primero

- [ ] 1.1 `[Unit]` Token solo en `/api/`
- [ ] 1.2 `[Unit]` Problem Details → `ApiError` con `code`, campos, `traceId` y mensaje del catálogo
- [ ] 1.3 `[Unit]` HTML y sin conexión → mensaje genérico
- [ ] 1.4 `[Unit]` 401 → cierra sesión y va a `/entrar`
- [ ] 1.5 Filas en `docs/test-inventory.md`; las pruebas fallan antes del código

## 2. Código

- [ ] 2.1 `Session`, `ApiError` y los dos interceptores, registrados en `app.config.ts`
- [ ] 2.2 `[V]` Lint, compilación y pruebas

## 3. Cierre

- [ ] 3.1 Marcar la historia como Hecha en EP-11
- [ ] 3.2 `openspec validate hu-11-04-interceptors-errors --strict`; archivar como último commit del PR
