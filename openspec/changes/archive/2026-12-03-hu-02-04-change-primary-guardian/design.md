## Context

- **Comprobado con una base de pruebas y un prototipo desechable:**
  - sin política de modificación, todo cambio falla;
  - en un solo guardado, 14 de 20 cambios fallaron (`23505`): el índice único rechaza el orden en que EF los envía;
  - en dos guardados dentro de una transacción, funcionaron 3 de 3;
  - dos peticiones a la vez, con reintento: 4 de 4 bien y un solo principal. Sin reintento, una falló siempre;
  - el historial de un cambio no guarda qué vínculo cambió;
  - con una política para OWNER y ADMIN, STAFF cambia cero filas por SQL;
  - la base permite dejar a un jugador sin principal.
- **Leído en el código:** `GuardianLink` es la única entidad con `HasKey` de varias columnas; el historial de altas ya guarda los dos ids.
- **Sin comprobar:** el aislamiento de la ruta nueva y la corrección del historial.

## Goals / Non-Goals

**Goals:** cambiar el principal sin dejar nunca cero ni dos, y que el historial diga de quién.

**Non-Goals:** cobros, quitar vínculos, cambiar `is_emergency_contact`.

## Contrato

- `PATCH /api/v1/tenants/{tenantId}/players/{playerId}/guardians/{guardianId}` (Bearer; OWNER, ADMIN) → 200.
- Petición: `{ isPrimary, relationship, receivesNotifications }`. Todos opcionales, al menos uno. `null` es lo mismo que no enviarlo. `isPrimary` solo puede ser `true`; `relationship` nunca es `SELF`.
- Respuesta: `{ playerId, guardianId, relationship, isPrimary, receivesNotifications }`.
- 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND`.

## Decisions

- **Orden de reglas:** el vínculo existe (404) → no se cambia el parentesco de un vínculo `SELF` (400) → si pasa a principal, no se sabe menor (400) → guardar. Al que ya es principal no se le revisa la edad, porque nada cambia.
- **Guardar:** una transacción `RepeatableRead`. Primero se quita el principal anterior; después se marca el nuevo y se guardan los demás datos. Alternativas descartadas: un solo guardado (falla según el orden); un solo `UPDATE` en SQL (también dio `23505`, y el SQL directo no pasa por el historial).
- **A la vez:** con `23505` o `40001` se descarta lo leído y se repite, hasta 5 intentos, como en `SaveLegalProfile`. Si se agotan, el error se propaga (500).
- **RLS:** política `guardian_links_update` con academia de la ruta y rol OWNER o ADMIN, en `using` y `with check`. STAFF sigue pudiendo insertar.
- **Historial:** si la clave tiene varias columnas y hubo algún cambio, el interceptor agrega esas columnas al antes y al después. `entity_id` sigue vacío, como dice 5.4. Las filas de `audit_logs` ya guardadas no cambian.
- **Fecha de hoy:** `IAcademyClock`, como en HU-02.03.

## Archivos

- `Modules/People/Features/ChangeGuardianLink/*` (cinco archivos) y `PeopleModule.cs`.
- `Shared.Infrastructure/Persistence/AuditSaveChangesInterceptor.cs`.
- `database/policies/guardian_links.sql` y la migración `AddGuardianLinkUpdate`.
- Pruebas: `People/ChangeGuardianLinkTests.cs` (Int), `People/ChangeGuardianLinkValidatorTests.cs` (Unit) y las de auditoría (Int).

## Migration Plan

La migración aplica `guardian_links.sql`, que se puede repetir. Para volver atrás, `Down` quita `guardian_links_update`.

## Risks / Trade-offs

- [Un parentesco fuera de la lista responde 400 sin decir el campo, porque falla al leer el JSON, en código común] → decidido por el Product Owner: se corrige en HU-00.11.
- [El interceptor es común a todas las tablas] → solo cambia con clave de varias columnas; se prueba también una tabla con clave de una.
- [La base no impide cero principales] → la API no acepta `isPrimary: false` y guarda todo o nada.
- [La política deja a OWNER y ADMIN cambiar cualquier columna del vínculo por SQL] → solo la API se conecta como `app_api`; `anon` y `authenticated` no tienen privilegios.
- [Un acudiente sin fecha de nacimiento cuenta como adulto] → igual que HU-02.03.
