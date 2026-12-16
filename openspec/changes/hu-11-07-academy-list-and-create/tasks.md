Quién: **Codex**.

## 1. Pruebas primero

- [ ] 1.1 `[Unit]` Crear con dueño nuevo (envía) y con cuenta (no envía), con su aviso
- [ ] 1.2 `[Unit]` Correo fallido: avisa, recarga y no crea de nuevo
- [ ] 1.3 `[Unit]` Bloqueo al enviar, `SLUG_TAKEN` y validación en su campo sin perder lo escrito
- [ ] 1.4 Filas en `docs/test-inventory.md`; las pruebas fallan antes del código

## 2. Código

- [ ] 2.1 Almacén de la feature y lista W2 con sus estados
- [ ] 2.2 Diálogo W3, avisos y «Reenviar»
- [ ] 2.3 Mensaje de `SLUG_TAKEN` en `packages/domain`; móvil: typecheck y Jest
- [ ] 2.4 `[V]` Lint, compilación y pruebas

## 3. Revisión manual

- [ ] 3.1 `[M]` Con Supabase y API locales (correos en Mailpit, `http://127.0.0.1:54324`): lista y estados, «Reenviar», comparar con W2, W3 y W5. Detener lo encendido

## 4. Cierre

- [ ] 4.1 Marcar la historia como Hecha en EP-11
- [ ] 4.2 `openspec validate hu-11-07-academy-list-and-create --strict`; archivar como último commit del PR
