## 1. Boceto

- [ ] 1.1 Actualizar «Agregar acudiente» y el error de celular repetido en los bocetos y esperar la aprobación

## 2. Pruebas primero

- [x] 2.1 `[Unit]` El validador exige el celular a todo acudiente nuevo
- [x] 2.2 `[Int]` Inscribir, vincular y corregir con el celular de otro acudiente (criterios 1 a 3)
- [x] 2.3 `[Int]` Jugadores que repiten, otra academia y acudiente borrado (criterios 4 y 6)
- [x] 2.4 `[Int]` Dos registros a la vez, 20 repeticiones (criterio 5)
- [x] 2.5 `[Int]` Acudiente sin celular, nuevo y guardado (criterios 7 y 8)
- [x] 2.6 Dar un celular propio a cada acudiente en las pruebas existentes y adaptar las que cubrían los criterios 3 y 4 de HU-02.13, sin quitar cobertura
- [x] 2.7 Actualizar `docs/test-inventory.md` en el mismo commit de cada prueba

## 3. API

- [x] 3.1 Consulta en `PersonQueries` y error en `RegisterPlayer` y `LinkGuardian`
- [x] 3.2 Celular obligatorio en el validador y el handler de `LinkGuardian`
- [x] 3.3 `CorrectPerson` con transacción serializable y la comprobación
- [x] 3.4 Índice normal `(tenant_id, phone)` en `Person`, con filtro `phone is not null and deleted_at is null`, y migración `AddPeoplePhoneIndex` (corrección aprobada el 2026-12-16)
- [x] 3.5 Reutilizar la consulta inicial de acudiente en `CorrectPerson` (corrección aprobada el 2026-12-16)

## 4. Móvil

- [x] 4.1 Mensajes en `packages/domain` y error en su campo en `form.ts` e «Inscribir»
- [x] 4.2 Celular siempre obligatorio en «Agregar acudiente»

## 5. Cierre

- [x] 5.1 Revisión de aislamiento (8 puntos)
- [x] 5.2 Regenerar `apps/api/openapi/v1.json`
- [x] 5.3 Aplicar los impactos en `docs/data-model.md` y `docs/conventions.md`
- [ ] 5.4 Marcar la historia como Hecha en la tabla de EP-02
- [x] 5.5 `openspec validate --strict`
- [x] 5.6 Ejecutar `dotnet build` y `dotnet test` completos tras las correcciones, incluida la prueba existente de 20 repeticiones, sin añadir pruebas
