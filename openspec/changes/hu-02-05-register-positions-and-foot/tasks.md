# Tasks

## 1. Pruebas primero

- [ ] 1.1 `[Unit]` Validador de posiciones: repetida, principal entre otras, otras sin principal, fuera de lista y solo una de las dos (criterio 2)
- [ ] 1.2 `[Int]` Guardar, reemplazar y quitar posiciones (criterio 1); inválidas sin cambios (criterio 2)
- [ ] 1.3 `[Int]` Pie dominante: se guarda, no cambia si no se envía, valor inválido 400 (criterio 3)
- [ ] 1.4 `[Int]` Ficha con posiciones en orden y pie, para VIEWER (criterio 4)
- [ ] 1.5 `[Int]` STAFF y VIEWER 403; otra academia 404 por las dos rutas; nada cambia (criterio 5)
- [ ] 1.6 `[Int]` RLS de `player_positions` por SQL como `app_api` (criterio 6); `DatabasePrivilegesTests` con las dos excepciones de `DELETE`
- [ ] 1.7 Confirmar que las nuevas fallan; actualizar `docs/test-inventory.md`

## 2. Base de datos y API

- [ ] 2.1 Enum `PlayerPosition`, entidad y configuración; migración `AddPlayerPositions` con `database/policies/player_positions.sql`, permisos y RLS
- [ ] 2.2 `UpdatePlayer`: posiciones y pie, validador y reemplazo en un `SaveChanges`
- [ ] 2.3 `GetPlayer`: `DominantFoot`, `PrimaryPosition`, `OtherPositions`
- [ ] 2.4 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; todas las pruebas de la API pasan

## 3. Móvil

- [ ] 3.1 `PickerSheet` con `multiple` y «Listo»
- [ ] 3.2 Boceto 8b: posición principal, «También juega de» y pie dominante
- [ ] 3.3 Ficha: «Posición» y «Pie dominante»
- [ ] 3.4 `pnpm` lint, typecheck y Jest del móvil pasan

## 4. Revisión manual en el celular `[M]`

- [ ] 4.1 Criterio 7 con owner, admin, staff y viewer (al final del flujo, con el Product Owner)

## 5. Cierre

- [ ] 5.1 Documentación: 5.4 (RLS de `player_positions`) y 5.2 (excepción de `DELETE`)
- [ ] 5.2 Autorrevisión de aislamiento (8 puntos); historia delicada: pedir revisión del Product Owner en el PR
- [ ] 5.3 Marcar la historia como Hecha en la tabla de EP-02
- [ ] 5.4 `openspec validate --strict`
