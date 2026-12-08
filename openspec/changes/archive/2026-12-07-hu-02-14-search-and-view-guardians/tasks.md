# Tasks

## 1. Pruebas primero

- [x] 1.1 `[Int]` Buscar acudientes por nombre, con `playersCount` y paginación (criterio 1)
- [x] 1.2 `[Int]` Documento exacto: encontrado, vacío, VIEWER 403 y uno solo de los dos 400 (criterio 2)
- [x] 1.3 `[Int]` Ficha del acudiente con contacto y jugadores (criterio 3)
- [x] 1.4 `[Int]` `guardians[].receivesNotifications` en la ficha del jugador (criterio 4)
- [x] 1.5 `[Int]` VIEWER: documento, celular y correo en `null`; no encuentra por documento (criterio 5)
- [x] 1.6 `[Int]` Borrado, otra academia (las dos rutas) y no acudiente → 404; búsqueda sin ellos; sin sesión 401 (criterio 6)
- [x] 1.7 Confirmar que las nuevas fallan; actualizar `docs/test-inventory.md`

## 2. API

- [x] 2.1 Slice `SearchGuardians` (endpoint, handler, respuesta); búsqueda de nombres compartida con `SearchPlayers` (`Features/PersonSearch.cs`)
- [x] 2.2 Slice `GetGuardian`
- [x] 2.3 `PlayerGuardian.ReceivesNotifications`
- [x] 2.4 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; todas las pruebas de la API pasan

## 3. Móvil

- [x] 3.1 Consultas de acudientes en `api.ts`
- [x] 3.2 Buscar con la sección de acudientes
- [x] 3.3 Ficha del acudiente (boceto 10) y «Ver ficha» en sus acciones (boceto 7b)
- [x] 3.4 Agregar acudiente: «Ya está registrado, se usan sus datos» (boceto 9)
- [x] 3.5 `pnpm` lint, typecheck y Jest del móvil pasan

## 4. Revisión manual en el celular `[M]`

- [x] 4.1 Criterio 7 con owner, staff y viewer (al final del flujo, con el Product Owner)

## 5. Cierre

- [x] 5.1 Documentación: 5.4 y 3.5
- [x] 5.2 Autorrevisión de aislamiento (8 puntos); historia delicada: pedir revisión del Product Owner en el PR
- [x] 5.3 Marcar la historia como Hecha en la tabla de EP-02
- [x] 5.4 `openspec validate --strict`


## 6. Ajustes de la prueba en el celular (2026-12-07)

- [x] 6.1 `[Int]` La lista trae `firstName`, `lastName` y `players` en orden, igual para VIEWER, sin jugadores de otra academia; actualizar `docs/test-inventory.md` si cambia el nombre de una prueba
- [x] 6.2 API, `openapi/v1.json` y `packages/api-client`
- [x] 6.3 Fila «Mamá de …», «Apellidos, Nombres» y letras, con prueba del texto
- [x] 6.5 Estados vacíos: ficha del acudiente y un solo bloque en Buscar
- [x] 6.4 Autorrevisión de aislamiento (8 puntos) y pedir revisión del Product Owner en el PR
- [x] 6.6 Ficha del acudiente en una columna, con el botón de correo
