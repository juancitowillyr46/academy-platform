# Design: HU-02.15 Pantallas de inicio, buscar y ficha del jugador

## Context

- La búsqueda (`SearchPlayersHandler`) une `players` con `people` y proyecta `PlayerListItem(Id, FullName, BirthDate, Status, PrimaryGuardianName)`. La ficha (`GetPlayerResponse`) ya oculta documento y celulares a VIEWER con `PrivateData.IsVisible`.
- Verificado: la política RLS `data_consents_select` solo deja leer a OWNER, ADMIN y STAFF. Para VIEWER, una subconsulta sobre `data_consents` no ve filas: sin tratarlo, todos saldrían «sin autorización».
- Verificado: `IAcademyClock.TodayAsync` (de `Tenancy.Contracts`) da la fecha de hoy de la academia; ya lo usan `CorrectPerson` y `ChangeGuardianLink`.
- La app tiene `(app)/index.tsx` con un inicio provisional, el cliente generado (`api`), TanStack Query, `ConfirmDialog`, `Button`, `Text` e `Input`. No tiene pestañas ni librería de íconos (`react-native-svg` sí está).

## Goals / Non-Goals

**Goals:** criterio 7 en la API; inicio, buscar, ficha y acciones en el móvil según 6.5 y el rol.

**Non-Goals:** inscribir (HU-02.17), corregir y agregar acudiente (HU-02.16), acudientes en la búsqueda (HU-02.14), deuda y cobros (EP-05), pantalla Academia (HU-01.11), mostrar la autorización en la ficha.

## Decisions

**Contrato**

| Método y ruta | Cambio | Roles | Errores nuevos |
|---|---|---|---|
| `GET /api/v1/tenants/{tenantId}/players?search&status&withoutConsent&page&pageSize` | Cada ítem agrega `age: int?` y `hasActiveConsent: bool?` (`null` para VIEWER). `withoutConsent=true` filtra a quienes no tienen autorización GENERAL sin revocar | OWNER, ADMIN, STAFF, VIEWER | 403 `INSUFFICIENT_ROLE` si VIEWER pide `withoutConsent=true` |
| `GET /api/v1/tenants/{tenantId}/players/{playerId}` | Agrega `age: int?` | Todos | — |

Sin cambios: `PATCH /players/{playerId}/guardians/{guardianId}` (`{ isPrimary: true }`), `DELETE /players/{playerId}/guardians/{guardianId}` → 204, `DELETE /players/{playerId}` → 204 (409 `PLAYER_HAS_CONSENTS`), y sus errores actuales. Otra academia → 404 como hoy.

**API** (slices existentes, sin abstracciones nuevas)
- `SearchPlayersHandler`:
  - recibe `bool? withoutConsent`;
  - si es `true` y el rol no ve datos privados → `INSUFFICIENT_ROLE` (403);
  - el filtro es `!db.Set<DataConsent>().Any(c => c.SubjectPersonId == p.PersonId && c.Purpose == General && c.RevokedAt == null)`. El filtro `Tenant` de EF y RLS limitan las autorizaciones a la academia;
  - la proyección agrega `HasActiveConsent` con la misma condición. Si el rol no la ve, devuelve `null` sin consultar.
- Edad: `Age.On(birthDate, today)` (años cumplidos; el 29 de febrero cumple el 28 en años no bisiestos), con `today` de `IAcademyClock`. Va en `Features/PlayerAge.cs`, junto a `PrivateData.cs`: código compartido por dos slices del mismo módulo, como ya se hace con `PrivateData`.
- `PlayerListItem` y `GetPlayerResponse` agregan `int? Age`. `PlayerListItem` agrega `bool? HasActiveConsent`.
- Se regeneran `openapi/v1.json` y `packages/api-client`.

**Móvil**
- Rutas (delgadas, 3.8):
  - `app/(app)/(tabs)/_layout.tsx`: `Tabs` de Expo Router con Inicio y Buscar (barra de 6.5: alto 64 más la zona segura, pastilla activa `primary-soft`);
  - `(tabs)/index.tsx` (inicio) y `(tabs)/search.tsx`;
  - `app/(app)/players/[playerId].tsx` (ficha, sin barra).
- `src/features/home/screens/home-screen.tsx`:
  - dos consultas con `pageSize=1`: activos (`status=ACTIVE`) y sin autorización (`status=ACTIVE&withoutConsent=true`, solo si el rol no es VIEWER);
  - el aviso navega a Buscar con `?filter=withoutConsent`;
  - mantiene «Cambiar de academia» y «Salir».
- `src/features/players/`:
  - `api.ts`: `usePlayerSearch` (`useInfiniteQuery`, 20 por página, búsqueda con retardo de 300 ms), `usePlayer`, `useMakePrimary`, `useUnlinkGuardian`, `useDeletePlayer`. Las mutaciones invalidan `["players", tenantId]`;
  - `screens/search-screen.tsx`, `screens/player-screen.tsx`;
  - `components/` para la fila de jugador, la fila de acudiente, el menú «Más» y los estados de carga, vacío y error;
  - `labels.ts`: estado, documento y parentesco en español.
- Menú «Más»: una hoja inferior (`Modal`) con las acciones según el rol, que lee `useActiveTenant().tenant.role`. Quitar y borrar usan `ConfirmDialog` con su consecuencia (textos de la pantalla 6 de los bocetos). Hacer principal no pide confirmación.
- Llamar: `Linking.openURL("tel:+57...")`. WhatsApp: `https://wa.me/<dígitos sin +>`.
- Errores: el mensaje de `packages/domain` según `code`; la ficha no cambia (sin actualización optimista).
- Íconos: componentes pequeños con `react-native-svg` en `src/shared/ui/icons`, sin dependencia nueva.

**Pruebas**
- `[Int]` en `SearchPlayersTests` (People): el escenario del criterio 7, con dos academias, autorizaciones GENERAL vigente, revocada y HEALTH, roles STAFF y VIEWER, y `age` en la búsqueda y en la ficha.
- `[M]` en el iPhone con Expo Go, según la lista del PR. Las pruebas de Jest que ya existen (rutas, errores) siguen pasando; no se agregan pruebas de pantallas (6.3).

## Risks / Trade-offs

- **Contar sin autorización en cada búsqueda** → una subconsulta `exists` por jugador, que puede usar el índice que ya existe sobre `(tenant_id, subject_person_id, granted_by_person_id, purpose, policy_version)`. Se revisa con `EXPLAIN` en la implementación; si hiciera falta otro índice, se para y se avisa antes de agregar una migración.
- **VIEWER** → nunca se le calcula la autorización y no puede filtrar por ella.
- **Edad en la zona de la academia** → una consulta a `tenants.timezone` por petición, como en los otros slices.
- **Inicio sin Inscribir** → queda más vacío hasta HU-02.17; es la regla de no mostrar lo que no funciona.
- **Sin pruebas automáticas de pantallas** → revisión manual (6.3), igual que en HU-10.05.
