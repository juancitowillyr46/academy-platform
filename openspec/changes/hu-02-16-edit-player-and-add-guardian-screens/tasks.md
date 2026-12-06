# Tasks

## 1. Pruebas primero

- [x] 1.1 `[Int]` En las pruebas de People: la ficha trae `firstName` y `lastName` para OWNER y VIEWER
- [x] 1.2 Confirmar que la prueba nueva falla

## 2. API

- [x] 2.1 `GetPlayerResponse`: `FirstName` y `LastName`
- [x] 2.2 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; todas las pruebas de la API pasan

## 3. Móvil

- [x] 3.1 Rutas: la ficha a `players/[playerId]/index`, `players/[playerId]/edit` y `players/[playerId]/guardians/new`; las pruebas de rutas siguen pasando
- [x] 3.2 Campos: fecha, opciones en pastillas y conversión de errores de la API a campos
- [x] 3.3 Editar datos: formulario lleno, solo lo que cambió, estado aparte, falla parcial con reintento y «Datos guardados» en la ficha
- [x] 3.4 Agregar acudiente: formulario y vuelta a la ficha
- [x] 3.5 Entradas según el rol: «Editar datos» en «Más» y «Agregar» en Acudientes
- [x] 3.6 `pnpm` lint, typecheck y Jest del móvil pasan
- [x] 3.7 Correcciones de la prueba en el celular (2026-12-06): calendario nativo compartido (`src/shared/ui/date-field`, regla en 6.5), «Editar datos», «Guardar cambios» y «Datos guardados», «×» en los formularios, selector de opciones de 6.5, integración de las correcciones de HU-02.15

## 4. Revisión manual en el iPhone `[M]`

- [x] 4.1 Con Supabase local, la API en la LAN y Expo Go: criterios 1 a 4 y 6 con owner, admin y staff, en claro y oscuro. Detener Supabase, la API y Metro al terminar. Probado por el Product Owner en su iPhone (2026-12-06), sin registro de cada rol y modo; aceptada así; los ajustes de diseño acordados ese día pasan al flujo de jugadores (forma de trabajo por flujo)

## 5. Cierre

- [x] 5.1 Autorrevisión de aislamiento (8 puntos) y marcar la historia como Hecha en la tabla de EP-02
- [x] 5.2 `openspec validate --strict`
