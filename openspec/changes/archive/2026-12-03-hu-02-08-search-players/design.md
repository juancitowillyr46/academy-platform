## Context

Comprobado en Supabase local, sin dejar cambios: `ILIKE` solo no encuentra "nunez" en "Núñez"; `normalize_search` sí. Un `%` sin escapar devuelve a todos; escapado, no. Con 5.000 nombres que coinciden y dos palabras, la búsqueda tarda unos 85 ms con esta función, parecido con `unaccent` (87 ms) y con `translate` (95 ms). Sin comprobar: la API, EF, los permisos por rol, y la velocidad con muchos usuarios a la vez.

## Goals / Non-Goals

**Goals:** encontrar un jugador rápido, sin mostrar datos de más a un VIEWER.

**Non-Goals:** saldos reales, índices de búsqueda, permisos por columna en la base.

## Contrato

- `GET /api/v1/tenants/{tenantId}/players?search&status&page&pageSize` (Bearer; todos los roles) → 200, página de `{ id, fullName, birthDate, status, primaryGuardianName }`.
- `GET .../players/{playerId}` (todos los roles) → 200 `{ id, fullName, birthDate, documentType, documentNumber, status, guardians: [{ id, fullName, phone, relationship, isPrimary }], balance: { pending, overdue } }`.
- 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 404 `RESOURCE_NOT_FOUND`.

## Decisions

- **Nombre:** cada palabra debe estar en el nombre completo normalizado, en cualquier orden. `%`, `_` y `\` se escapan. Espacios solos cuentan como sin búsqueda.
- **Documento:** igual al número completo, en mayúsculas. Solo OWNER, ADMIN y STAFF: la condición no se agrega a la consulta de VIEWER.
- **`normalize_search`:** función SQL inmutable, sin extensiones ni `security definer`; quita las tildes separando cada letra de su marca. Alternativa descartada: `unaccent`, que exige una extensión y dar a `app_api` acceso a otro esquema, sin ser más rápida.
- **Permisos de la función:** se quita a `public`, `anon` y `authenticated`; se da a `app_api`.
- **Uso desde EF:** la función se registra en `AppDbContext`; no hay SQL escrito a mano y los filtros `Tenant` y `SoftDelete` siguen activos.
- **Orden:** apellido y nombre normalizados, y al final el id.
- **Estado:** lista separada por coma; un valor desconocido → 400.
- **VIEWER:** documento y celular llegan en `null`. Lo decide el rol de `ITenantContext`; no se leen de la base en su consulta.
- **Acudientes:** principal primero; después por apellido, nombre e id. Sin acudiente principal, `primaryGuardianName` es `null`.
- **Saldo:** ceros fijos hasta EP-05.

## Archivos

- `Modules/People/Features/{SearchPlayers,GetPlayer}/*`, `PeopleModule.cs`.
- `Shared.Infrastructure/Persistence/SearchText.cs`, `AppDbContext.cs`.
- `database/functions/normalize_search.sql`, `database/roles/app_api.sql`.

## Migration Plan

Una migración `AddNormalizeSearch`, sin cambios de modelo: crea la función y sus permisos. `Down` la borra.

## Risks / Trade-offs

- [La base todavía deja a VIEWER leer documentos y celulares] → aceptado: los clientes no tienen acceso directo a la base, solo la API.
- [Sin índice, la búsqueda lee todos los jugadores de la academia] → aceptado; se revisa si una academia pasa de 5.000.
- [La búsqueda viaja en la URL y puede ser un documento] → se comprueba que los registros de la API no guarden la consulta; si la guardan, se detiene y se pregunta.
