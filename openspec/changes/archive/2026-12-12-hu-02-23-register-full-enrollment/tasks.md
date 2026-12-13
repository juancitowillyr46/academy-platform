## 1. Pruebas primero

- [x] 1.1 `[Unit]` validador: opcionales, ingreso futuro y `player.phone`
- [x] 1.2 `[Int]` registro completo y aislamiento; ingreso antes de nacer
- [x] 1.3 `[Int]` `SELF` sin celular; acudiente sin celular por id y por documento; no reemplaza
- [x] 1.4 Ajustar las pruebas actuales que registran principales sin celular; actualizar `docs/test-inventory.md`

## 2. Código

- [x] 2.1 `PlayerData`, validador y handler de `RegisterPlayer`
- [x] 2.2 `[Int]` + política `player_positions_insert` y migración: STAFF inserta posiciones

## 3. Cierre

- [x] 3.1 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`
- [x] 3.2 Docs 5.4, 5.5 y HU-02.01; marcar Hecha (la línea `Spec:` va al archivar)
- [x] 3.3 Revisión de aislamiento (8 puntos) y `openspec validate --strict`
