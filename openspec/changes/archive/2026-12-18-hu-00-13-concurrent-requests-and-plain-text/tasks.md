# Tasks

## 1. Pruebas primero

- [x] 1.1 `[Int]` 10 peticiones a la vez en las seis operaciones, sin 500 ni duplicados
- [x] 1.2 `[Int]` 10 cambios de posiciones a la vez
- [x] 1.3 `[Int]` `A_repeated_deadlock_saves_nothing` pasa de 5 a 12 intentos; el rechazo después de escribir ya lo cubre `A_failed_enrollment_registers_nobody`
- [x] 1.4 `[Unit]` caracteres de control en los cinco campos; `[Int]` carácter nulo en el nombre de la academia y en el motivo de quitar cobros
- [x] 1.5 `[Int]` borrar un jugador con pagos revertidos: hechos por él y aplicados a sus cobros
- [x] 1.6 `[Int]` nacimiento posterior al ingreso e igual al ingreso
- [x] 1.7 Filas de cada prueba en `docs/test-inventory.md`, en el mismo commit

## 2. Código

- [x] 2.1 Mover `SerializableTransaction` a `Shared.Infrastructure`, confirmar solo con éxito y 12 intentos; Billing lo usa desde ahí y pasan sus pruebas
- [x] 2.2 People y Tenancy usan el reintento compartido y se borran las copias; `UpdatePlayer` y `CreateConcept` también
- [x] 2.3 `WithoutControlCharacters()` reemplaza las 8 copias y se agrega a los cinco campos; pasa 1.4
- [x] 2.4 `HasPaymentsAsync` y el 409 en `DeletePlayer`; pasa 1.5
- [x] 2.5 Nacimiento contra ingreso en `CorrectPerson`; pasa 1.6

## 3. Cierre

- [x] 3.1 Suite completa, `dotnet format` y diff contra «Código terminado en la primera entrega»
- [x] 3.2 Regenerar `apps/api/openapi/v1.json` y comprobar que no cambia
- [x] 3.3 Docs: 6.1 (tabla de patrones y validación); marcar Hecha en la tabla de EP-00 y en `iterations.md`
- [x] 3.4 Revisión de aislamiento (8 puntos) y `openspec validate --strict`
