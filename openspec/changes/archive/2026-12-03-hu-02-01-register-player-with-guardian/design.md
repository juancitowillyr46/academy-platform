## Context

Comprobado en Supabase local: el índice único bloquea un documento repetido en la academia y lo permite en otra; la FK compuesta impide usar una persona de otra academia; sin documento se aceptan repetidos; `12345` y `12.345` cuentan como distintos. Leído en el código: el historial guarda todos los valores salvo los marcados con `[AuditIgnore]`, y no guarda `entity_id` en claves dobles. Sin comprobar: la API, la concurrencia, RLS de las tablas nuevas y la validez legal.

## Goals / Non-Goals

**Goals:** un registro completo o ninguno, sin duplicados y sin datos de menores en el historial.

**Non-Goals:** autorización de datos, consultas, edición, borrado.

## Contrato

- `POST /api/v1/tenants/{tenantId}/players` (Bearer; OWNER, ADMIN, STAFF) → 201 + `Location: /api/v1/tenants/{tenantId}/players/{playerId}`.
- Petición: `{ player: { firstName, lastName, birthDate, documentType, documentNumber }, guardian: { existingGuardianId | firstName, lastName, documentType, documentNumber, phone, email }, relationship }`. Con `SELF`, `guardian` va vacío; con otro parentesco es obligatorio. Con `existingGuardianId` no se envían los demás campos.
- Respuesta: `{ playerId, guardianId, relationship, isPrimary }`.
- 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `DOCUMENT_ALREADY_EXISTS`.

## Decisions

- **Reglas de la petición:** nombres y apellidos obligatorios, hasta 100, sin caracteres de control; documento de 3 a 20 letras o números ASCII, guardado en mayúsculas; celular `+` y 8 a 15 dígitos; correo opcional, hasta 254; nacimiento desde 1900 y no futuro.
- **Fecha de hoy:** puerto `IAcademyClock` en `Tenancy.Contracts`, con adaptador en Tenancy que lee `tenants.timezone`. Se usa para el ingreso, la edad y la fecha futura. Razón de 6.1: comunicación entre módulos. Alternativa descartada: cambiar `resolve_tenant_access`, que es la barrera B3.
- **Guardar:** EF en una transacción. Se busca la persona por documento; si existe, se reutiliza sin cambiar sus datos, salvo la fecha de nacimiento vacía. Si ya es jugador → 409. Si otra petición se cruza (`23505`), se descarta lo leído y se repite, hasta 5 intentos.
- **Edad:** `SELF` exige 18 años. Si la persona ya tiene fecha de nacimiento guardada, vale esa.
- **Historial:** `[AuditIgnore]` en nombres, documento, nacimiento, celular, correo, datos de facturación, dirección, municipio y `attributes`. En `guardian_links` (clave doble) `entity_id` queda vacío; los dos ids y el parentesco quedan en el detalle.
- **RLS:** leen los miembros activos (HU-02.08: "como miembro"); insertan OWNER, ADMIN y STAFF. Solo `people` tiene `update`, para esos roles. Nadie borra.
- **Claves:** FK compuestas `(tenant_id, …)`; índice único parcial de documento (`deleted_at is null`) y de un principal por jugador.

## Archivos

- `Modules/People/Features/RegisterPlayer/*`, `Modules/People/Persistence/*`, `Modules/People/Domain/`, `PeopleModule.cs`.
- `Modules/Tenancy.Contracts/IAcademyClock.cs`, adaptador en `Modules/Tenancy/Infrastructure/`, `TenancyModule.cs`; registro del modelo de People en las pruebas de base.
- `database/policies/{people,players,guardians,guardian_links}.sql`.

## Migration Plan

Una migración `AddPlayersAndGuardians`: tablas, FK a `tenants` y `auth.users`, FK de `tenant_members.person_id`, RLS y políticas. `Down` las quita.

## Risks / Trade-offs

- [Un documento mal escrito por primera vez crea otra persona] → unir o corregir personas será otra historia.
- [Se reutiliza a la persona aunque el nombre enviado sea otro] → decisión del Product Owner; un documento equivocado podría vincular a otra persona de la misma academia. La app debe mostrar a quién se vinculó (HU-02.08).
- [No se comprueba que el acudiente sea adulto si no hay fecha] → aceptado.
- [Se guardan datos antes de la autorización] → no usar datos reales hasta HU-02.02.
