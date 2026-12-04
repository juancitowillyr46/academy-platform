## Context

- **Comprobado con una base real:** `receivesNotifications = false` se guarda; la base rechaza un vínculo repetido (`23505`, `pk_guardian_links`); STAFF puede insertar por SQL un vínculo de un menor consigo mismo; un segundo acudiente vinculado puede autorizar los datos del menor.
- **Leído en el código:** RLS ya deja insertar a OWNER, ADMIN y STAFF, y no a VIEWER. La ficha ya muestra varios acudientes.
- **Sin comprobar:** el endpoint, que aún no existe.

## Goals / Non-Goals

**Goals:** agregar un acudiente sin duplicar personas ni vínculos, sin tocar al principal.

**Non-Goals:** migraciones, cambios de RLS, quitar o editar vínculos.

## Contrato

- `POST /api/v1/tenants/{tenantId}/players/{playerId}/guardians` (Bearer; OWNER, ADMIN, STAFF) → 201 + `Location: /api/v1/tenants/{tenantId}/players/{playerId}`.
- Petición: `{ existingGuardianId | firstName, lastName, documentType, documentNumber, phone, email, relationship, receivesNotifications }`.
- Con `existingGuardianId` no se envían los datos de la persona. `relationship` es obligatorio y nunca `SELF`. `email` y `receivesNotifications` (por defecto `true`) son opcionales.
- Respuesta: `{ playerId, guardianId, relationship, isPrimary, receivesNotifications }`.
- 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `GUARDIAN_ALREADY_LINKED`.

## Decisions

- **Orden de reglas:** jugador existe (404) → acudiente existe (404) → no es el mismo jugador (400) → no se sabe menor (400) → no está vinculado (409) → guardar.
- **Guardar:** un solo `SaveChanges`. Si otra petición se cruza (`23505`), se descarta lo leído y se repite, hasta 5 intentos. Al repetir, el vínculo ya existe y responde 409. Alternativa descartada: convertir todo `23505` en 409, porque el choque puede ser por la persona y no por el vínculo.
- **Persona por documento:** se reutiliza sin cambiar sus datos. Si todavía no es acudiente, se le agrega el rol.
- **Código compartido:** la búsqueda por documento pasa a una extensión de `IQueryable` en `Persistence/`, usada por los dos slices (6.1). El validador es propio del slice: la petición es plana y sus campos tienen otros nombres.
- **Fecha de hoy:** `IAcademyClock`, como en HU-02.01.
- **Historial:** lo escribe el interceptor; los datos personales ya llevan `[AuditIgnore]`.

## Archivos

- `Modules/People/Features/LinkGuardian/*` (cinco archivos) y `PeopleModule.cs`.
- `Modules/People/Persistence/`: extensión de búsqueda; `RegisterPlayerHandler.cs` la usa.
- Pruebas: `People/LinkGuardianTests.cs` (Int) y `People/LinkGuardianValidatorTests.cs` (Unit).

## Migration Plan

Ninguna migración. Para volver atrás se revierte el código.

## Risks / Trade-offs

- [Vincular deja autorizar los datos del menor y, en HU-05.01, pagar] → solo OWNER, ADMIN y STAFF; queda en el historial.
- [Un vínculo equivocado no se puede quitar todavía] → HU-02.09, después de HU-02.04.
- [La base no impide `SELF` de un menor] → lo impide la API, la única que escribe; decidido por el Product Owner.
- [Un acudiente sin fecha de nacimiento cuenta como adulto] → igual que HU-02.01.
