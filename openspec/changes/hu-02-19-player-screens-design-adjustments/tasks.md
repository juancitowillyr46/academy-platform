# Tasks

## 1. Pruebas primero

- [x] 1.1 `[Int]` La ficha trae `joinedAt` para OWNER y VIEWER (criterio 4)
- [x] 1.2 `[Int]` `PATCH /players` con solo `joinedAt`: se guarda; futura o anterior al nacimiento → 400 en `joinedAt`; otra academia → 404 (criterio 5)
- [x] 1.3 `[Unit]` Validador: sin estado ni fecha es inválido
- [x] 1.4 Actualizar `docs/test-inventory.md` (también las renombradas). Las nuevas no se corrieron en rojo antes del código: se escribieron primero y el código se agregó en la misma sesión

## 2. API

- [x] 2.1 `GetPlayerResponse`: `JoinedAt`
- [x] 2.2 Renombrar `ChangePlayerStatus` a `UpdatePlayer` con `Status?` y `JoinedAt?`, validador y regla del nacimiento
- [x] 2.3 Regenerar `apps/api/openapi/v1.json` y `packages/api-client`; todas las pruebas de la API pasan

## 3. Móvil

- [x] 3.1 `PickerSheet` a `src/shared/ui`, buscador desde 11 opciones; `legal-profile-screen` lo importa de ahí
- [x] 3.2 Formularios: listas en `SelectField` + hoja, « *» y nota, sin «(opcional)», también «Datos legales»; `InfoNote` con párrafos
- [x] 3.3 Buscar: sin «Cancelar», sin aviso en filas, filtro «Sin autorización» (no VIEWER) y entrada desde el inicio
- [x] 3.4 Ficha: dos secciones, «Sin registrar», «Editar» por sección; «Más» solo con «Borrar»
- [x] 3.5 Boceto 8 sin estado; boceto 8b nuevo con fecha de ingreso y estado, una llamada
- [x] 3.6 `pnpm` lint, typecheck y Jest del móvil pasan

## 4. Revisión manual en el celular `[M]`

- [ ] 4.1 Criterios 1–3 y 6–8 con owner, admin, staff y viewer, en claro y oscuro (al final del flujo, con el Product Owner)

## 5. Cierre

- [x] 5.1 Documentación: 6.5 y 3.5
- [ ] 5.2 Autorrevisión de aislamiento (8 puntos) y marcar la historia como Hecha en la tabla de EP-02
- [ ] 5.3 `openspec validate --strict`


## 6. Ajustes de la prueba en el celular (2026-12-07)

- [x] 6.1 `[Int]` `GET /players` trae `firstName` y `lastName`; contrato y cliente regenerados
- [x] 6.2 Fechas, bandera, ícono de WhatsApp y «Apellidos, Nombres» (trabajo ya escrito, sin commit)
- [x] 6.3 Fecha de nacimiento DD/MM/AAAA en el campo
- [x] 6.4 Celular «300 5550101» y documento con puntos, con prueba de los formatos
- [x] 6.5 Fila de jugador, letras con dos o más iniciales e inicio sin aviso
- [x] 6.7 Estados vacíos con ícono y mensaje (criterio 14)
- [x] 6.6 `pnpm` lint, typecheck y Jest; `openspec validate --strict`

## Ficha en una columna (2026-12-07)

- [x] Acudientes primero, una columna, etiqueta del documento y botones pequeños
- [ ] Revisión en el celular del criterio 2 `[M]`
- [x] Quitar el ícono de los títulos de sección en toda la app (criterio 15)
- [x] Iniciales en la fila del jugador en Buscar (criterio 13)
