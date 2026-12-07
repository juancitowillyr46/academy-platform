# Tasks

## 1. Pruebas primero

- [ ] 1.1 `[Int]` Buscar acudientes por nombre, con `playersCount` y paginación (criterio 1)
- [ ] 1.2 `[Int]` Documento exacto: encontrado, vacío, VIEWER 403 y uno solo de los dos 400 (criterio 2)
- [ ] 1.3 `[Int]` Ficha del acudiente con contacto y jugadores (criterio 3)
- [ ] 1.4 `[Int]` `guardians[].receivesNotifications` en la ficha del jugador (criterio 4)
- [ ] 1.5 `[Int]` VIEWER: documento, celular y correo en `null`; no encuentra por documento (criterio 5)
- [ ] 1.6 `[Int]` Borrado, otra academia (las dos rutas) y no acudiente → 404; búsqueda sin ellos; sin sesión 401 (criterio 6)
- [ ] 1.7 Confirmar que las nuevas fallan; actualizar `docs/test-inventory.md`

## 2. API

- [ ] 2.1 Slice `SearchGuardians` (endpoint, handler, respuesta); búsqueda de nombres compartida con `SearchPlayers`
- [ ] 2.2 Slice `GetGuardian`
- [ ] 2.3 `PlayerGuardian.ReceivesNotifications`
- [ ] 2.4 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; todas las pruebas de la API pasan

## 3. Móvil

- [ ] 3.1 Consultas de acudientes en `api.ts`
- [ ] 3.2 Buscar con la sección de acudientes
- [ ] 3.3 Ficha del acudiente (boceto 10) y «Ver ficha» en sus acciones (boceto 7b)
- [ ] 3.4 Agregar acudiente: «Ya está registrado, se usan sus datos» (boceto 9)
- [ ] 3.5 `pnpm` lint, typecheck y Jest del móvil pasan

## 4. Revisión manual en el celular `[M]`

- [ ] 4.1 Criterio 7 con owner, staff y viewer (al final del flujo, con el Product Owner)

## 5. Cierre

- [ ] 5.1 Documentación: 5.4 y 3.5
- [ ] 5.2 Autorrevisión de aislamiento (8 puntos); historia delicada: pedir revisión del Product Owner en el PR
- [ ] 5.3 Marcar la historia como Hecha en la tabla de EP-02
- [ ] 5.4 `openspec validate --strict`
