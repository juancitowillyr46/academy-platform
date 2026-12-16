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

- **Comprobación en la API, sin índice.** Un índice sobre `people` impediría que los jugadores repitan el número. Se descartan un trigger (SQL y bloqueos que mantener) y copiar el celular en `guardians` (dato duplicado).
- **Una sola consulta** en `PersonQueries`, usada por los tres casos: otra persona con ese celular y con fila en `guardians`. Los filtros nombrados ya limitan a la academia y a los no borrados.
- **Cuándo se comprueba:** solo cuando la persona pasa a ser acudiente o cambia su celular. Así los duplicados guardados no bloquean otras correcciones ni nuevos vínculos de ese acudiente.
- **`CorrectPerson`** pasa a transacción serializable con reintento en `40001`; sin eso, la comprobación no resiste dos peticiones a la vez. `23505` sigue siendo `DOCUMENT_ALREADY_EXISTS`.
- **Acudiente guardado sin celular:** `LinkGuardian` exige el número siempre. Se completa en «Editar acudiente».

## Archivos

- `Modules/People/.../Persistence/PersonQueries`, `Features/RegisterPlayer`, `Features/LinkGuardian` (handler y validador), `Features/CorrectPerson`.
- `packages/domain/src/errors/messages.ts`: mensaje nuevo; `GUARDIAN_PHONE_REQUIRED` pasa a «El acudiente necesita un celular.».
- `apps/mobile/src/features/players`: `form.ts`, `screens/add-guardian-screen.tsx`, `screens/enroll-screen.tsx`.

## Migración

Ninguna.

## Risks / Trade-offs

- Sin respaldo en la base: un camino futuro que cree acudientes debe comprobarlo.
- Sin índice sobre `people.phone`, la lectura serializable puede abarcar más filas y provocar reintentos; agotados los cinco, responde 500. Se mide con la prueba de 20 repeticiones (sin verificar hoy).
