# Tasks

## 1. Pruebas primero

- [x] 1.1 `[Int]` En las pruebas de la búsqueda de People: `age` y `hasActiveConsent` (GENERAL vigente, revocada, solo HEALTH, sin autorización), `withoutConsent=true` con `status=ACTIVE` (3 y `totalCount` 3), la autorización de otra academia no cuenta, VIEWER con `null` y 403 `INSUFFICIENT_ROLE` al filtrar, y `age` en la ficha
- [x] 1.2 Confirmar que la prueba nueva falla

## 2. API

- [x] 2.1 `PlayerAge` (años cumplidos en una fecha) en `Features/`
- [x] 2.2 `SearchPlayers`: parámetro `withoutConsent`, regla de rol, filtro, `HasActiveConsent` y `Age` en `PlayerListItem`, con `IAcademyClock`
- [x] 2.3 `GetPlayer`: `Age` en `GetPlayerResponse`
- [x] 2.4 `EXPLAIN` del filtro sobre la semilla local (sin migración salvo aviso)
- [x] 2.5 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; todas las pruebas de la API pasan

## 3. Móvil

- [x] 3.1 Íconos con `react-native-svg` (inicio, buscar, más, llamar, WhatsApp, aviso) y etiquetas en español (estado, documento, parentesco)
- [x] 3.2 Rutas: `(app)/(tabs)` con Inicio y Buscar, y `(app)/players/[playerId]`; las pruebas de rutas que ya existen siguen pasando
- [x] 3.3 Inicio: activos, aviso sin autorización (no para VIEWER), Buscar, «Cambiar de academia» y «Salir»
- [x] 3.4 Buscar: texto con retardo, Activos/Todos, filtro desde el aviso, carga al bajar, vacío, carga y error
- [x] 3.5 Ficha: datos, acudientes con llamar y WhatsApp, según el rol
- [x] 3.6 «Más»: hacer principal, quitar y borrar con confirmación; errores de `packages/domain` sin cambiar la ficha
- [x] 3.7 `pnpm` lint, typecheck y Jest del móvil pasan
- [x] 3.8 Correcciones de la prueba en el celular (2026-12-06): teclado de Buscar que se cierra y «×»; ficha como la pantalla 5 (iniciales, dos columnas, íconos, «Más» como texto); acciones del acudiente en su fila

## 4. Revisión manual en el iPhone `[M]`

- [x] 4.1 Con Supabase local, la API en la LAN y Expo Go: criterios 1 a 6 y 8 con owner, admin, staff y viewer, en claro y oscuro. Detener Supabase, la API y Metro al terminar. Probado por el Product Owner en su iPhone (2026-12-06), sin registro de cada rol y modo; aceptada así; los ajustes de diseño acordados ese día pasan al flujo de jugadores (forma de trabajo por flujo)

## 5. Cierre

- [x] 5.1 Aplicar los impactos en `docs/`: 3.5 de `architecture.md` (pantallas construidas)
- [x] 5.2 Autorrevisión de aislamiento (8 puntos) y marcar la historia como Hecha en la tabla de EP-02
- [x] 5.3 `openspec validate --strict`
