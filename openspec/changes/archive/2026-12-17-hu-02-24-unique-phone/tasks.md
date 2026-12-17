## 1. Boceto

- [x] 1.1 Actualizar «Agregar acudiente» y el error de celular repetido en los bocetos y esperar la aprobación

## 2. Pruebas primero

- [x] 2.1 `[Unit]` El validador comprueba el formato cuando se envía el celular; la obligatoriedad efectiva se cubre en integración (aprobado por el PO el 2026-12-16)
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
- [x] 5.4 Marcar la historia como Hecha en la tabla de EP-02
- [x] 5.5 `openspec validate --strict`
- [x] 5.6 Ejecutar `dotnet build` y `dotnet test` completos tras la revisión anterior del índice y la consulta de acudiente, incluida la prueba existente de 20 repeticiones, sin añadir pruebas en esa revisión

## 6. Ampliación aprobada durante la prueba en celular (2026-12-16)

- [x] 6.1 Actualizar la historia primero y el cambio OpenSpec: criterios 10 a 13, contrato, diseño y aprobación de bocetos; validar con `--strict`
- [x] 6.2 Pruebas primero: consulta de celular, roles, formatos, exclusión, borrados y aislamiento A/B (criterio 11), y `phoneEnding` en ambas ramas de `by-document` (criterio 12); inventario en el mismo commit
- [x] 6.3 Implementar `CheckGuardianPhone` y minimizar `PersonByDocumentResponse`/`FoundPerson`
- [x] 6.4 Regenerar OpenAPI y `packages/api-client`
- [x] 6.5 Implementar `usePhoneInUse` con 400 ms en las cuatro pantallas; conservar jugadores con celular repetido y errores de números ocultos al guardar
- [x] 6.6 Tarjetas con `phoneEnding` y ejemplos del criterio 13, incluidos `DateField` y `DocumentField`
- [x] 6.7 Aplicar impactos en 6.5 de convenciones, contrato del README de EP-02 y pregunta abierta de VIEWER
- [x] 6.8 Ejecutar build y test completos de API, Jest, tipos y lint del móvil; revisión de aislamiento de ocho puntos del endpoint y validación estricta final
- [x] 6.9 Adaptar `LinkGuardian` al celular efectivo: formato enviado en el validador, obligación en handler y casos de integración del criterio 7; actualizar inventario de las pruebas adaptadas
