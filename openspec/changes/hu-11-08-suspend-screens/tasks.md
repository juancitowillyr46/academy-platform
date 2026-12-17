Quién: **Codex**.

## 1. Pruebas primero

- [ ] 1.1 `[Unit]` Suspender: sin motivo no confirma; con motivo envía y recarga
- [ ] 1.2 `[Unit]` Reactivar envía y recarga
- [ ] 1.3 `[Unit]` 409: avisa y recarga
- [ ] 1.4 Filas en `docs/test-inventory.md`; las pruebas fallan antes del código

## 2. Código

- [ ] 2.1 Acciones de la lista y los dos diálogos
- [ ] 2.2 `[V]` Lint, compilación y pruebas

## 3. Revisión manual

- [ ] 3.1 `[M]` Con Supabase y API locales, suspender y reactivar, comparando con W4 y W5. Detener lo encendido

## 4. Cierre

- [ ] 4.1 Marcar la historia como Hecha en EP-11 (y el estado de la épica si ya no queda nada del MVP, también en la tabla 7.2)
- [ ] 4.2 `openspec validate hu-11-08-suspend-screens --strict`; archivar como último commit del PR
