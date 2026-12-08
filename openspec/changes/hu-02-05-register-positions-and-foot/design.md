# Design: HU-02.05 Registrar posiciones y pie dominante

## Context

- Verificado:
  - `players.dominant_foot` existe, con su `check` y `DominantFoot { Right, Left, Both }`, pero ninguna ruta lo cambia ni lo devuelve;
  - `player_positions` está en 5.4 (PK `(player_id, position)`, `is_primary`, un único parcial para la principal) y no existe en las migraciones.
- Verificado:
  - las políticas viven en `database/policies/*.sql` (reejecutables) y las migraciones las leen como recurso, por ejemplo `AddGuardianLinkDelete`;
  - `guardian_links` es la única tabla con `DELETE` para `app_api`, y lo comprueba `DatabasePrivilegesTests`.
- Depende de HU-02.19: el slice `UpdatePlayer` y la pantalla `player-data-screen` (boceto 8b).

## Goals / Non-Goals

**Goals:** criterios 1 a 7.

**Non-Goals:**
- usar las posiciones en grupos o partidos (EP-03);
- filtrar Buscar por posición.

## Decisions

**Contrato** (prefijo `/api/v1/tenants/{tenantId}`)

| Método y ruta | Cambio | Roles |
|---|---|---|
| `PATCH /players/{playerId}` | Acepta `primaryPosition` (`string \| null`), `otherPositions` (`string[]`), `dominantFoot`; las dos de posiciones juntas; todos opcionales, al menos un campo en la petición | OWNER, ADMIN |
| `GET /players/{playerId}` | Agrega `dominantFoot`, `primaryPosition`, `otherPositions` | Todos |

Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND`.

`otherPositions` se devuelve en el orden de la lista: GOALKEEPER, DEFENDER, MIDFIELDER, FORWARD.

**Migración `AddPlayerPositions`**
- Columnas:
  - `player_positions (tenant_id, player_id, position, is_primary)` más las de auditoría;
  - PK `(player_id, position)`;
  - FK compuesta `(tenant_id, player_id) → players (tenant_id, person_id)`;
  - `check` de `position` generado desde el enum.
- Índices:
  - único parcial `(player_id) where is_primary`;
  - índice `(tenant_id)`.
- RLS habilitado y `database/policies/player_positions.sql`, con el mismo patrón que `guardian_links`:
  - `select` para miembros;
  - `insert`, `update` y `delete` solo para `has_role(OWNER, ADMIN)`.
- `grant select, insert, update, delete` a `app_api`; se revoca todo a `anon` y `authenticated`.
- El `Down` borra la tabla.

**API**
- Entidad `PlayerPosition : ITenantEntity, IAuditable`. Sin `ISoftDeletable`: es una relación pura y su borrado queda en `audit_logs`.
- `UpdatePlayerRequest` agrega `Position? PrimaryPosition`, `IReadOnlyList<Position>? OtherPositions` y `DominantFoot? DominantFoot`. El enum se llama `Position` porque `PlayerPosition` es la entidad (cambio al implementar).
- La presencia de las posiciones se decide con `OtherPositions != null`:
  - `otherPositions` siempre viene como lista, aunque esté vacía, cuando se cambian las posiciones;
  - `primaryPosition` se toma como `null` si no viene con ella.
  - Las dos llegan juntas: si llega `primaryPosition` sin `otherPositions`, responde 400.
- Validador:
  - sin repetidas;
  - la principal no va entre las otras;
  - otras posiciones sin principal → 400;
  - los valores, por el conversor.
- Handler:
  - si cambian las posiciones, borra las actuales y agrega las nuevas en una transacción, con dos `SaveChanges`: primero el borrado y luego el resto (cambio al implementar: en uno solo, EF no deja agregar una clave que acaba de borrar y no asegura que la principal anterior se borre antes de insertar la nueva);
  - si son iguales a las actuales, no toca nada (sin auditoría).
- `GetPlayer` proyecta las posiciones y `DominantFoot`.

**Móvil**
- `PickerSheet` agrega `multiple`: marcas en varias filas y el botón «Listo» abajo; sin `multiple` se cierra al elegir, como hoy.
- `player-data-screen` (boceto 8b) agrega:
  - «Posición principal» (elegirla la quita de las otras);
  - «También juega de» (muestra «Volante, Delantero» o «Ninguna»; si no hay principal, queda deshabilitada);
  - «Pie dominante»;
  - una sola llamada con lo que cambió.
- Ficha: «Posición» y «Pie dominante» en «Datos del jugador».
- Etiquetas en `labels.ts`.

**Pruebas:**
- unitarias del validador (criterio 2);
- integración por criterio de la API (1 a 5);
- RLS de `player_positions` en `RlsPolicyTests` (criterio 6);
- `DatabasePrivilegesTests` actualizada a las dos excepciones.

El resto `[M]`.

## Risks / Trade-offs

- [Dar `DELETE` a `app_api` en otra tabla] → solo en una relación pura, con política para OWNER y ADMIN y auditoría. Lo confirma el Product Owner en la revisión del PR.
- [Borrar y volver a insertar deja dos filas de auditoría por posición] → se acepta: el historial queda completo y no hay datos personales.
- [Dos peticiones a la vez cambian las posiciones] → la PK y el único parcial evitan duplicados. La segunda puede fallar con `23505` y responder 500; se agrega el reintento de `RegisterPlayer` solo si la prueba lo muestra (no hay criterio de concurrencia).
