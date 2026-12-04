## Context

- **Leído en el código:** personas, jugadores y acudientes ya tienen `deleted_at`; `Remove()` se convierte en borrado lógico y el filtro `SoftDelete` los oculta. Jugador y acudiente usan `person_id` como llave, por eso no se borra un rol suelto. `guardian_links` ya se puede borrar (HU-02.09). `players` y `people` ya se pueden modificar; `guardians` no. `LinkGuardianHandler` no usa transacción; `RegisterConsentHandler` es serializable.
- **Sin comprobar:** las rutas nuevas y la política nueva.

## Goals / Non-Goals

**Goals:** borrar jugadores y acudientes registrados por error, sin dejar datos rotos, con permisos en la API y en la base.

**Non-Goals:** recuperar lo borrado; revisar deudas y pagos (no existen todavía).

## Contrato

- `DELETE /api/v1/tenants/{tenantId}/players/{playerId}` (Bearer; OWNER, ADMIN) → 204.
- `DELETE /api/v1/tenants/{tenantId}/guardians/{guardianId}` (Bearer; OWNER, ADMIN) → 204.
- 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `PLAYER_HAS_CONSENTS` · 409 `GUARDIAN_IN_USE` · 409 `GUARDIAN_HAS_CONSENTS` · 409 `PERSON_HAS_OTHER_ROLE`.

## Decisions

- **`DeletePlayer`** (serializable, reintento en 40001): jugador (404) → autorización vigente sobre él (409) → la persona es acudiente de otro jugador (409) → borra los vínculos del jugador, el jugador, su rol de acudiente si lo tiene (vínculo SELF) y la persona → por cada otro acudiente que quedó sin vínculos, que no es jugador y sin autorizaciones vigentes, borra acudiente y persona. Un solo `SaveChanges`.
- **`DeleteGuardian`** (serializable, reintento en 40001): acudiente (404) → tiene vínculos (409 `GUARDIAN_IN_USE`) → autorización vigente que dio o sobre él (409) → es jugador (409) → borra acudiente y persona.
- **`LinkGuardian`** pasa a serializable con reintento en 40001, para que un borrado a la vez haga reintentar a uno de los dos. `RegisterConsent` ya lo es.
- **RLS:** política `guardians_update` con la academia de la ruta y rol OWNER o ADMIN, en `using` y `with check`.
- **Rutas:** `DeletePlayer` en el grupo de jugadores; `DeleteGuardian` en un grupo nuevo `/guardians` con la etiqueta Guardians.

## Archivos

- `Modules/People/Features/DeletePlayer/*`, `Features/DeleteGuardian/*`, `Features/LinkGuardian/LinkGuardianHandler.cs`, `PeopleModule.cs`.
- `database/policies/guardians.sql` y la migración `AddGuardianUpdate`.
- Pruebas: `People/DeletePersonTests.cs` (Int).

## Migration Plan

La migración aplica `guardians.sql`, que se puede repetir. Para volver atrás, `Down` quita `guardians_update`.

## Risks / Trade-offs

- [Un acudiente sin jugadores que también es jugador queda como acudiente sin vínculos] → no se ve en ninguna parte y no bloquea nada.
- [Borrar a alguien con deudas o pagos cuando existan] → HU-04.03 y HU-05.01 tienen el criterio.
- [Lo borrado no se recupera desde la app] → los datos quedan guardados y el historial dice quién borró.
