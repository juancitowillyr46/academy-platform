## Context

El celular está en `people`; ser acudiente es tener fila en `guardians`. `RegisterPlayer` y `LinkGuardian` ya usan transacciones serializables con reintento; `CorrectPerson` no usa transacción.

## Goals / Non-Goals

**Goals:** ningún acudiente nuevo o cambiado repite el celular de otro de su academia.

**Non-Goals:** limpiar datos guardados; avisar mientras se escribe; los celulares de usuarios, datos legales e invitaciones.

## Contrato

| Ruta | Cambio |
|---|---|
| `POST /api/v1/tenants/{tenantId}/players` | 409 `GUARDIAN_PHONE_ALREADY_EXISTS`, `errors["guardian.phone"]` o `errors["player.phone"]` |
| `POST /api/v1/tenants/{tenantId}/players/{playerId}/guardians` | 409 igual, `errors["phone"]`; 400 en `phone` si un acudiente nuevo va sin él |
| `PATCH /api/v1/tenants/{tenantId}/people/{personId}` | 409 igual, `errors["phone"]` |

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
