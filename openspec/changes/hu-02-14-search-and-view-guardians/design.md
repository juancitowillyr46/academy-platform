# Design: HU-02.14 Buscar y ver acudientes

## Context

- Verificado:
  - `SearchPlayersHandler` normaliza el texto con `SearchText` (palabras en cualquier orden, comodines literales);
  - solo encuentra por documento si `PrivateData.IsVisible` (OWNER, ADMIN y STAFF);
  - pagina con `PagedResult<T>` y ordena por apellido, nombre e id normalizados.
- Verificado:
  - `Guardian` (`PersonId` como clave, `ISoftDeletable`, filtros `Tenant` y `SoftDelete`);
  - `GuardianLink(PlayerId, GuardianPersonId, Relationship, IsPrimary, ReceivesNotifications)`;
  - `Person` con documento, celular y correo;
  - no hay rutas GET de acudientes.
- Verificado: RLS de `guardians`, `guardian_links` y `people` ya permite leer a los miembros activos (HU-02.01/02.08). VIEWER lee las tablas; el ocultamiento es de la API, como en jugadores.

## Goals / Non-Goals

**Goals:** criterios 1 a 7.

**Non-Goals:**
- lo que debe el acudiente (HU-05.03);
- editar al acudiente desde su ficha;
- «Ya está registrado» al inscribir (HU-02.17, flujo 32).

## Decisions

**Contrato** (prefijo `/api/v1/tenants/{tenantId}`)

| Método y ruta | Respuesta | Roles |
|---|---|---|
| `GET /guardians?search=&documentType=&documentNumber=&page=&pageSize=` | 200 `{ items: [{ id, fullName, documentType, documentNumber, phone, playersCount }], page, pageSize, totalCount, totalPages }` | `search`: todos; `documentType` + `documentNumber`: OWNER, ADMIN, STAFF |
| `GET /guardians/{guardianId}` | 200 `{ id, fullName, documentType, documentNumber, phone, email, players: [{ playerId, fullName, relationship, isPrimary, receivesNotifications }] }` | Todos |
| `GET /players/{playerId}` | `guardians[]` agrega `receivesNotifications` | Todos |

Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND`.

Para VIEWER: `documentType`, `documentNumber`, `phone` y `email` llegan en `null`.

**API**
- `SearchGuardians`:
  - mismo patrón que `SearchPlayers`, sobre `Guardian` unido a `Person`;
  - las mismas validaciones de `search` (largo y caracteres de control);
  - `documentType` y `documentNumber` van juntos o ninguno (400 si llega uno solo), y con ellos se hace una coincidencia exacta por tipo y número;
  - con documento exacto, VIEWER recibe 403 desde el handler, como `withoutConsent`;
  - `playersCount` es una subconsulta de `GuardianLink`.
- La lógica de nombres de `SearchPlayersHandler.Search` se extrae a un método interno de `People` que comparten los dos slices.
  - Es reutilización dentro del módulo: no crea una abstracción nueva de 6.1.
  - Si al implementarlo resulta más claro dejarlo duplicado, se deja duplicado y se dice en el PR.
- `GetGuardian`: busca el `Guardian` por id (los filtros dan 404 si es de otra academia o está borrado), su `Person` y sus vínculos con el nombre de cada jugador; los jugadores van ordenados por nombre.
- `PlayerGuardian` agrega `bool ReceivesNotifications`.

**Móvil**
- `api.ts`: `useGuardianSearch(search)`, `useGuardian(id)` y `useGuardianByDocument(type, number)`, que se activa con el documento completo.
- Buscar:
  - una sección «Acudientes» bajo los jugadores, con las primeras coincidencias;
  - solo con texto escrito y sin los filtros de jugador.
- Ruta `app/(app)/guardians/[guardianId].tsx` con `guardian-screen`: contacto (llamar y WhatsApp como en la ficha) y jugadores a cargo; tocar un jugador abre su ficha.
- `guardian-actions` agrega «Ver ficha».
- `add-guardian-screen`: al completar el documento consulta `useGuardianByDocument`. Si existe, muestra la nota y oculta nombres y celular, y envía `existingGuardianId`.

**Pruebas:** integración en las pruebas de People, una por criterio de la API, más la isolación y la sesión. El resto `[M]`.

## Risks / Trade-offs

- [La búsqueda exacta revela si alguien existe] → solo la usan los roles que registran personas (decisión del Product Owner).
- [Dos consultas en Buscar] → la de acudientes pide solo la primera página; se acepta para el MVP.
- [Acudiente con todos sus jugadores borrados] → al borrar el jugador se borra el acudiente sin otros jugadores (HU-02.11), así que no queda huérfano.


## Ajustes de la prueba en el celular (2026-12-07)

- `GuardianListItem` agrega `FirstName`, `LastName` y `Players` (`FirstName`, `Relationship`), ordenados por fecha de nacimiento, nombre e id.
- Los jugadores se leen en una sola consulta para los acudientes de la página (`GuardianLink` unido a `Person`, con los filtros `Tenant` y `SoftDelete`), no una por fila.
- `playersCount` se conserva para no romper el contrato.
- El texto de la fila lo arma el móvil con una función pura.
- Ficha del acudiente en una columna con los botones de `contact-button.tsx` (HU-02.19). Editarlo es HU-02.22.
