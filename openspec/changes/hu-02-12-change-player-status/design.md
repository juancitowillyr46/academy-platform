## Context

- **Leído en el código:** `players` no tiene política de modificación ("no use case changes it"); el estado ya existe (`PlayerStatus`, texto con `check`) y la búsqueda filtra por él. `enrollments` todavía no existe.
- **Sin comprobar:** la ruta nueva.

## Goals / Non-Goals

**Goals:** cambiar el estado con permisos en la API y en la base, y que quede en el historial.

**Non-Goals:** reglas de transición, fecha de salida, efectos en inscripciones o cobros.

## Contrato

- `PATCH /api/v1/tenants/{tenantId}/players/{playerId}` (Bearer; OWNER, ADMIN) → 200.
- Petición: `{ status }` (ACTIVE, INACTIVE, GRADUATED), obligatorio.
- Respuesta: `{ id, status }`.
- 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND`.

## Decisions

- **Slice `ChangePlayerStatus`:** lee el jugador (404), asigna el estado y guarda. Sin cambios, EF no escribe nada ni hay fila en el historial. Cuando llegue HU-02.05, la misma ruta suma campos opcionales.
- **RLS:** política `players_update` con academia de la ruta y rol OWNER o ADMIN, en `using` y `with check`. STAFF sigue pudiendo insertar.
- **A la vez:** gana el último; no hace falta transacción especial (un solo campo).

## Archivos

- `Modules/People/Features/ChangePlayerStatus/*` (cinco archivos) y `PeopleModule.cs`.
- `database/policies/players.sql` y la migración `AddPlayerUpdate`.
- Pruebas: `People/ChangePlayerStatusTests.cs` (Int) y `People/ChangePlayerStatusValidatorTests.cs` (Unit).

## Migration Plan

La migración aplica `players.sql`, que se puede repetir. Para volver atrás, `Down` quita `players_update`.

## Risks / Trade-offs

- [Un jugador inactivo puede seguir con inscripciones y mensualidades hasta EP-04] → hoy no existen; HU-04.03 y HU-04.05 tienen el criterio.
- [No hay fecha de salida] → el historial guarda cuándo cambió el estado.
