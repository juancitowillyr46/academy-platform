Historia: [docs/backlog/epic-02-players-guardians/hu-02-20-gender-and-league-card.md](../../../docs/backlog/epic-02-players-guardians/hu-02-20-gender-and-league-card.md)

# Proposal: HU-02.20 Registrar el género y el carné de la liga

## Why

Para armar las categorías, la academia necesita el género de cada jugador. Y cuando la liga lo pide, necesita el número de su carné a mano. Hoy no existen ninguno de los dos datos.

## What Changes

- **Base de datos:**
  - columna `people.gender`, que admite nulos, con `check` FEMALE, MALE o UNDISCLOSED;
  - columna `players.league_card_number`, de texto y que admite nulos.
- **API:**
  - `PATCH /people/{personId}` acepta `gender`;
  - `PATCH /players/{playerId}` acepta `leagueCardNumber`: de 1 a 20 letras o números, que se guardan en mayúsculas y pueden repetirse entre jugadores;
  - `GET /players/{playerId}` agrega los dos, en `null` para VIEWER.
- **Móvil:**
  - «Género» en «Datos personales», editable en el boceto 8 con «Femenino», «Masculino» y «Prefiere no decir»;
  - «Carné de la liga» en «Datos del jugador», editable en el boceto 8b;
  - un VIEWER no ve ninguno de los dos.

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `players`: género y carné de la liga.
- `mobile-players`: los dos campos en la ficha y en los bocetos 8 y 8b.

## Impact

- **Módulo `People`:**
  - enum `Gender`;
  - `Person.Gender` y `Player.LeagueCardNumber`;
  - los slices `CorrectPerson`, `UpdatePlayer` y `GetPlayer`.
- **Base de datos:** migración `AddGenderAndLeagueCard`, sin RLS nueva porque las tablas ya la tienen.
- **Contrato:** `openapi/v1.json` y `packages/api-client` regenerados.
- **Móvil:** la ficha, `edit-player-screen`, `player-data-screen` y `labels.ts`.
- **Documentación:** 5.4.
- **Delicada** (datos de menores): revisión del Product Owner en el PR.
