## 1. Pruebas primero

- [ ] 1.1 `[Int]` registro con y sin inscripción, todo o nada, aislamiento
- [ ] 1.2 `[Int]` migración de jugadores existentes
- [ ] 1.3 `[Unit]` petición del móvil; `docs/test-inventory.md`

## 2. Código

- [ ] 2.1 `IEnrollPlayer` y `RegisterPlayer` en una transacción
- [ ] 2.2 Migración `EnrollExistingPlayers`
- [ ] 2.3 Paso 3 en «Inscribir»

## 3. Cierre

- [ ] 3.1 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`
- [ ] 3.2 Docs 5.5; marcar Hecha
- [ ] 3.3 Revisión de aislamiento (8 puntos) y `openspec validate --strict`
