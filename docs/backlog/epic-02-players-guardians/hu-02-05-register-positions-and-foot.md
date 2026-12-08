# HU-02.05 Registrar posiciones y pie dominante
MVP · M · Depende de: HU-02.19

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/database-rls, openspec/specs/mobile-players, openspec/specs/players

**Descripción:** como owner o admin, quiero registrar la posición principal, las otras posiciones y el pie dominante de un jugador, para conocer su perfil de juego al armar grupos y partidos.

**Criterios de aceptación**
1. `[Int]` Dado `PATCH /players/{playerId}`, cuando un owner o admin envía `primaryPosition` y `otherPositions` (`GOALKEEPER`, `DEFENDER`, `MIDFIELDER`, `FORWARD`), entonces quedan guardadas: una principal y las demás secundarias, reemplazando las anteriores; `primaryPosition` en `null` con `otherPositions` vacío las quita todas.
2. `[Int]` Dada una posición repetida, o la principal también entre las otras, o otras posiciones sin principal, entonces responde 400 `VALIDATION_ERROR` en el campo y nada cambia.
3. `[Int]` Dado `dominantFoot` (`RIGHT`, `LEFT` o `BOTH`), cuando se envía, entonces se guarda; otro valor → 400 `VALIDATION_ERROR`. Lo que no se envía no cambia.
4. `[Int]` Dada la ficha (`GET /players/{playerId}`), entonces trae `dominantFoot`, `primaryPosition` y `otherPositions` (en el orden de la lista), para todos los roles.
5. `[Int]` Dado un staff o viewer, cuando envía estos datos, entonces responde 403 `INSUFFICIENT_ROLE`; dado un jugador de otra academia, 404; en los dos casos nada cambia.
6. `[Int]` Dadas las posiciones de un jugador, entonces la academia A no lee ni escribe las de B (RLS de `player_positions`).
7. `[M]` En el móvil, "Datos del jugador" de la ficha muestra "Posición" (la principal) y "Pie dominante" ("Sin registrar" si no hay); se editan en el boceto 8b con dos listas ("Posición principal" y "También juega de", que permite varias y se cierra con "Listo") y la lista "Pie dominante" ("Derecho", "Izquierdo", "Ambos").

**Contrato**
- `PATCH /api/v1/tenants/{tenantId}/players/{playerId}` acepta `primaryPosition` (o `null`), `otherPositions` (lista) y `dominantFoot`, opcionales; las dos de posiciones van juntas.
- `GET /api/v1/tenants/{tenantId}/players/{playerId}` agrega `dominantFoot`, `primaryPosition` y `otherPositions`.
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND`.

**Notas técnicas:** tabla `player_positions` (PK `(player_id, position)`, `is_primary` con único parcial por jugador), descrita en 5.4 y aún sin crear: migración con RLS (leen los miembros activos, escriben OWNER y ADMIN) y borrado real, porque es una relación pura (queda en `audit_logs`). `players.dominant_foot` ya existe. Pasa de Post-MVP a MVP por decisión del Product Owner (2026-12-06, flujo 31); el pie va en "Datos del jugador" para guardar cada pantalla con una sola llamada. Etiquetas: Arquero, Defensa, Volante, Delantero. La selección múltiple se agrega a la hoja compartida de HU-02.19. Tabla nueva con RLS: historia delicada.

**Impacto en arquitectura:** —
**Impacto en documentación:** [5.4](../../data-model.md) (RLS de `player_positions`).
