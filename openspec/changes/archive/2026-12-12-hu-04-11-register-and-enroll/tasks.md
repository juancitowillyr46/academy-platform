## 1. Pruebas primero

- [x] 1.1 `[Int]` registro con y sin inscripción, todo o nada, aislamiento
- [x] 1.2 `[Int]` migración de jugadores existentes
- [x] 1.3 `[Unit]` petición del móvil; `docs/test-inventory.md`

## 2. Código

- [x] 2.1 `IEnrollPlayer` y `RegisterPlayer` en una transacción
- [x] 2.2 Migración `EnrollExistingPlayers`
- [x] 2.3 Paso 3 en «Inscribir»

## 3. Cierre

- [x] 3.1 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`
- [x] 3.2 Docs 5.5; marcar Hecha
- [x] 3.3 Revisión de aislamiento (8 puntos) y `openspec validate --strict`
