Historia: [HU-02.24](../../../docs/backlog/epic-02-players-guardians/hu-02-24-unique-phone.md) — Celular único por acudiente.

## Why

Cada acudiente de la academia debe tener su propio celular para que los avisos lleguen a la persona correcta. Hoy se puede registrar a dos acudientes con el mismo número, y a uno sin celular si no recibe avisos.

## What Changes

- 409 `GUARDIAN_PHONE_ALREADY_EXISTS` al inscribir, agregar un acudiente o corregir sus datos con el celular de otro acudiente. Los jugadores lo pueden repetir.
- **BREAKING**: todo acudiente nuevo necesita celular, y uno guardado sin él no se vincula a otro jugador, aunque no reciba avisos.
- Móvil: el celular siempre es obligatorio en «Agregar acudiente»; el error se consulta después de 400 ms y bloquea el envío. Ejemplos de entrada en las cuatro pantallas.
- Consulta de disponibilidad de celular limitada a OWNER, ADMIN y STAFF y a la academia, sin identificar personas.
- **BREAKING**: `by-document` entrega `phoneEnding` en lugar del celular completo.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `players`: celular único entre acudientes y obligatorio para todos.
- `mobile-players`: campo obligatorio y error de número repetido.

## Impact

- Módulo People: `RegisterPlayer`, `LinkGuardian`, `CorrectPerson`. Sin tablas nuevas; migración `AddPeoplePhoneIndex` para el índice normal `(tenant_id, phone)` de `people`.
- Móvil: formularios de acudiente y catálogo de errores (`packages/domain`).
- `docs/data-model.md` (5.4 y 5.5) y `docs/conventions.md` (6.2).
- Pruebas que hoy repiten un celular entre acudientes distintos.
