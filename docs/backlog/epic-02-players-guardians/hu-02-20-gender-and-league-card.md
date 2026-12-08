# HU-02.20 Registrar el género y el carné de la liga
MVP · S · Depende de: HU-02.19, HU-02.10

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/mobile-players, openspec/specs/players

**Descripción:** como owner o admin, quiero registrar el género y el número del carné de la liga de un jugador, para armar las categorías y tener a mano el carné cuando la liga lo pida.

**Criterios de aceptación**
1. `[Int]` Dado `PATCH /people/{personId}` (HU-02.10), cuando se envía `gender` (`FEMALE`, `MALE` o `UNDISCLOSED`), entonces se guarda; otro valor → 400 `VALIDATION_ERROR` (sin nombrar el campo: la API rechaza el valor al leer el JSON, como en todas las listas cerradas; decisión del Product Owner, 2026-12-06). Es opcional y, si no se envía, no cambia.
2. `[Int]` Dado `PATCH /players/{playerId}`, cuando se envía `leagueCardNumber` de 1 a 20 letras o números sin espacios, entonces se guarda en mayúsculas; mal escrito → 400 `VALIDATION_ERROR` en `leagueCardNumber`. Es opcional y puede repetirse entre jugadores.
3. `[Int]` Dada la ficha (`GET /players/{playerId}`), entonces trae `gender` y `leagueCardNumber`; para un VIEWER, los dos en `null` (datos personales, como el documento).
4. `[Int]` Dado un jugador de otra academia, cuando se envían estos datos, entonces responde 404 y nada cambia.
5. `[M]` En el móvil, "Datos personales" de la ficha muestra "Género" y "Datos del jugador" muestra "Carné de la liga" ("Sin registrar" si no hay); se editan en los bocetos 8 (género, lista "Femenino", "Masculino", "Prefiere no decir") y 8b (carné). Un VIEWER no los ve.

**Contrato**
- `PATCH /api/v1/tenants/{tenantId}/people/{personId}` acepta `gender` (opcional).
- `PATCH /api/v1/tenants/{tenantId}/players/{playerId}` acepta `leagueCardNumber` (opcional).
- `GET /api/v1/tenants/{tenantId}/players/{playerId}` agrega `gender` y `leagueCardNumber` (`null` para VIEWER).
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND`.

**Notas técnicas:** columnas nuevas `people.gender` (text, nulo, `check` FEMALE, MALE, UNDISCLOSED) y `players.league_card_number` (text, nulo); migración. Decisiones del Product Owner (2026-12-06): el género es opcional con "Prefiere no decir"; el carné es de la liga, alfanumérico de hasta 20 caracteres, sin exigir que sea único hasta conocer las reglas de la liga; el número de camiseta queda con los grupos (EP-03). El género de un menor es un dato personal: solo lo necesario y oculto para VIEWER (Ley 1581). Toca datos de menores: historia delicada.

**Impacto en arquitectura:** —
**Impacto en documentación:** [5.4](../../data-model.md) (`people.gender`, `players.league_card_number` y sus listas cerradas).
