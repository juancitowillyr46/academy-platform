# Tasks

## 1. Pruebas primero

- [ ] 1.1 `[Int]` Género: se guarda, no cambia si no se envía, valor inválido 400 (criterio 1)
- [ ] 1.2 `[Int]` Carné: se guarda en mayúsculas, repetido entre jugadores, mal escrito 400 (criterio 2)
- [ ] 1.3 `[Int]` Ficha con género y carné para STAFF y en `null` para VIEWER (criterio 3)
- [ ] 1.4 `[Int]` Otra academia → 404 por las dos rutas, nada cambia (criterio 4)
- [ ] 1.5 Confirmar que las nuevas fallan; actualizar `docs/test-inventory.md`

## 2. Base de datos y API

- [ ] 2.1 Enum `Gender`, columnas y migración `AddGenderAndLeagueCard`
- [ ] 2.2 `CorrectPerson` con `Gender`; `UpdatePlayer` con `LeagueCardNumber`; `GetPlayer` con los dos y `PrivateData`
- [ ] 2.3 Comprobar que `gender` no aparece en `audit_logs`; si aparece, ocultarlo con su prueba
- [ ] 2.4 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; todas las pruebas de la API pasan

## 3. Móvil

- [ ] 3.1 Boceto 8: «Género»; boceto 8b: «Carné de la liga»
- [ ] 3.2 Ficha: las dos filas, no para VIEWER
- [ ] 3.3 `pnpm` lint, typecheck y Jest del móvil pasan

## 4. Revisión manual en el celular `[M]`

- [ ] 4.1 Criterio 5 con admin y viewer (al final del flujo, con el Product Owner)

## 5. Cierre

- [ ] 5.1 Documentación: 5.4 (`people.gender`, `players.league_card_number` y sus listas)
- [ ] 5.2 Autorrevisión de aislamiento (8 puntos); historia delicada: pedir revisión del Product Owner en el PR
- [ ] 5.3 Marcar la historia como Hecha en la tabla de EP-02
- [ ] 5.4 `openspec validate --strict`
