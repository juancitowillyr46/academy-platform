## Context

El celular está en `people`; ser acudiente es tener fila en `guardians`. `RegisterPlayer` y `LinkGuardian` ya usan transacciones serializables con reintento; `CorrectPerson` no usa transacción.

## Goals / Non-Goals

**Goals:** ningún acudiente nuevo o cambiado repite el celular de otro de su academia.

**Non-Goals:** limpiar datos guardados; los celulares de usuarios, datos legales e invitaciones.

## Contrato

| Ruta | Cambio |
|---|---|
| `POST /api/v1/tenants/{tenantId}/players` | 409 `GUARDIAN_PHONE_ALREADY_EXISTS`, `errors["guardian.phone"]` o `errors["player.phone"]` |
| `POST /api/v1/tenants/{tenantId}/players/{playerId}/guardians` | 409 igual, `errors["phone"]`; 400 en `phone` si un acudiente nuevo va sin él |
| `PATCH /api/v1/tenants/{tenantId}/people/{personId}` | 409 igual, `errors["phone"]` |
| `GET /api/v1/tenants/{tenantId}/guardians/phone-in-use?phone=%2B573101111111&exceptPersonId={uuid?}` | 200 `{ "inUse": bool }`; OWNER, ADMIN, STAFF; 400 `VALIDATION_ERROR` y 403 para VIEWER |
| `GET /api/v1/tenants/{tenantId}/people/by-document` | **Cambio de contrato:** `exact.phone` y `otherTypes[].phone` pasan a `phoneEnding`, cuatro dígitos o `null` |

Título «Celular repetido», detalle «Ese celular ya es de otro acudiente.»

## Decisions

- **Comprobación en la API, sin índice único.** Un índice único sobre `people` impediría que los jugadores repitan el número. Se añade un índice normal en `(tenant_id, phone)`, filtrado por `phone is not null and deleted_at is null`, para limitar los bloqueos de la transacción serializable al número consultado. Se descartan un trigger (SQL y bloqueos que mantener) y copiar el celular en `guardians` (dato duplicado).
- **Una sola consulta** en `PersonQueries`, usada por los tres casos: otra persona con ese celular y con fila en `guardians`. Los filtros nombrados ya limitan a la academia y a los no borrados.
- **Cuándo se comprueba:** solo cuando la persona pasa a ser acudiente o cambia su celular. Así los duplicados guardados no bloquean otras correcciones ni nuevos vínculos de ese acudiente.
- **`CorrectPerson`** pasa a transacción serializable con reintento en `40001`; sin eso, la comprobación no resiste dos peticiones a la vez. `23505` sigue siendo `DOCUMENT_ALREADY_EXISTS`. Se consulta una sola vez si la persona es acudiente y se reutiliza ese resultado al comprobar su celular.
- **Acudiente guardado sin celular:** `LinkGuardian` exige el número siempre. Se completa en «Editar acudiente».

## Archivos

- `Modules/People/.../Persistence/Person` (configuración EF), `PersonQueries`, `Features/RegisterPlayer`, `Features/LinkGuardian` (handler y validador), `Features/CorrectPerson`.
- `Migrations/*AddPeoplePhoneIndex*` y `AppDbContextModelSnapshot`.
- `packages/domain/src/errors/messages.ts`: mensaje nuevo; `GUARDIAN_PHONE_REQUIRED` pasa a «El acudiente necesita un celular.».
- `apps/mobile/src/features/players`: `form.ts`, `screens/add-guardian-screen.tsx`, `screens/enroll-screen.tsx`.

## Migración

`AddPeoplePhoneIndex`: índice normal, no único, en `people (tenant_id, phone)`, con filtro `phone is not null and deleted_at is null`. No modifica filas ni impide los celulares repetidos de jugadores o los duplicados ya guardados. La configuración EF de `Person` y el snapshot incluyen el índice.

## Risks / Trade-offs

- Sin respaldo de unicidad en la base: el índice es normal y un camino futuro que cree acudientes debe comprobar la regla.
- El índice normal en `(tenant_id, phone)` limita los bloqueos de la lectura serializable al número consultado. No elimina los conflictos de concurrencia: se conservan los cinco intentos y la prueba existente de 20 repeticiones debe seguir respondiendo 201 y 409, nunca 500.

## Ampliación aprobada el 2026-12-16

- Slice `CheckGuardianPhone` en People: request de query sin tenant, respuesta `CheckGuardianPhoneResponse(bool InUse)`, validador FluentValidation con el formato internacional de People (`+` y 8 a 15 dígitos), handler de lectura con `PersonQueries.WithGuardianPhone` y exclusión de `exceptPersonId`. Registro en `PeopleModule`, sin tocar el host ni crear migraciones.
- Ruta con `RequireTenantRole(Owner, Admin, Staff)`. No devuelve personas ni teléfonos. Filtros Tenant y SoftDelete de ambas tablas y RLS intactos. El 409 al guardar sigue siendo la autoridad ante concurrencia.
- `FoundPerson.PhoneEnding` sustituye a `Phone` en `PersonByDocumentResponse`, tanto en coincidencia exacta como otros tipos. El cliente se regenera desde OpenAPI. La tarjeta y el estado «tiene celular» usan el sufijo; nunca se usa como celular completo al guardar.
- `usePhoneInUse` espera 400 ms como `useDocumentLookup`, consulta solo números válidos, descarta resultados de valores anteriores y bloquea mientras consulta o el número está en uso. En edición usa `exceptPersonId`; un jugador que no es acudiente mantiene el permiso de repetir celular. La búsqueda por documento ya informa `isGuardian`.
- La inscripción consulta solo el campo visible de quien queda como acudiente, no el celular opcional de un jugador. Un celular guardado oculto conserva el aviso del 409 encima del botón.
- Ejemplos del criterio 13 en los campos de las cuatro pantallas y en `DateField`/`DocumentField`, sin datos ficticios en placeholders.
- Datos personales: el riesgo de probar números ya existe con el documento, restringido a la academia y a los mismos roles. Se minimiza la respuesta; no se cambia en esta historia la visibilidad de celulares de acudientes para VIEWER en `GET /players/{id}`: se registra como pregunta abierta.

- Aprobación adicional del PO (2026-12-16): `LinkGuardian` admite `phone: null` para una persona existente con celular guardado. El validador solo comprueba el formato enviado; el handler exige el celular efectivo en la transacción. Persona nueva o aún no acudiente sin celular efectivo → 400 `VALIDATION_ERROR` en `phone`; acudiente ya guardado sin celular → 409 `GUARDIAN_PHONE_REQUIRED`, como antes. Se adapta la prueba unitaria de formato y se conserva la obligación en integración (criterio 7, solo `[Int]`).
