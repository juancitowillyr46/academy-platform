# Design: HU-02.20 Registrar el género y el carné de la liga

## Context

- Verificado:
  - `people` y `players` no tienen género ni carné;
  - `CorrectPersonRequest` usa `null` = no cambia y rechaza una petición sin datos;
  - `UpdatePlayer` llega con HU-02.19 y HU-02.05;
  - `PrivateData.IsVisible` oculta datos personales a VIEWER.
- Decisiones del Product Owner (2026-12-06):
  - el género es opcional y tiene «Prefiere no decir»;
  - el carné es de la liga, alfanumérico de hasta 20 caracteres y no tiene que ser único;
  - la camiseta va con los grupos (EP-03).

## Goals / Non-Goals

**Goals:** criterios 1 a 5.

**Non-Goals:**
- el género de los acudientes en sus pantallas;
- categorías por género (EP-03);
- vaciar el género o el carné (igual que el celular: se cambian, no se vacían).

## Decisions

**Contrato** (prefijo `/api/v1/tenants/{tenantId}`)

| Método y ruta | Cambio | Roles |
|---|---|---|
| `PATCH /people/{personId}` | Acepta `gender` (`FEMALE`, `MALE`, `UNDISCLOSED`), opcional | OWNER, ADMIN |
| `PATCH /players/{playerId}` | Acepta `leagueCardNumber` (`^[A-Za-z0-9]{1,20}$`), opcional | OWNER, ADMIN |
| `GET /players/{playerId}` | Agrega `gender`, `leagueCardNumber` (`null` para VIEWER) | Todos |

Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND`.

**Migración `AddGenderAndLeagueCard`**
- `people.gender text null` con `check` desde el enum (`ck_people_gender`).
- `players.league_card_number text null`, sin índice único.
- No hay RLS ni permisos nuevos: las columnas heredan las políticas de su tabla.
- El `Down` borra las dos columnas.

**API**
- Enum `Gender { Female, Male, Undisclosed }` con `UpperSnakeEnumConverter`.
- `CorrectPersonRequest` agrega `Gender?`, que cuenta como dato para la regla «sin datos».
- `UpdatePlayerRequest` agrega `string? LeagueCardNumber`; el validador aplica el patrón y el handler lo guarda con `ToUpperInvariant()`.
- `GetPlayerResponse` agrega `Gender?` y `LeagueCardNumber?` con `PrivateData.IsVisible`.
- Auditoría: el interceptor ya oculta los datos personales de `people`. Se verifica que `gender` también quede fuera, y si no, se agrega a la lista de columnas ocultas.

**Móvil**
- `labels.ts`: `GENDER_LABELS`.
- Boceto 8: «Género», lista de 3 opciones en la hoja, opcional.
- Boceto 8b: «Carné de la liga», campo de texto en mayúsculas automáticas, sin espacios, validado si tiene valor.
- Ficha: las dos filas, salvo para VIEWER.

**Pruebas:** integración por criterio de la API (1 a 4) en las pruebas de People. Si el interceptor necesita la columna en su lista, se agrega una prueba de auditoría «sin género». El resto `[M]`.

## Desviaciones en la implementación

- Auditoría: el interceptor sí copiaba `gender`; se marcó `[AuditIgnore]` como el resto de datos personales y `Saves_the_gender` comprueba que no llega a `audit_logs`. `league_card_number` también se marcó, porque la ficha lo trata como dato personal (oculto para VIEWER).
- El carné se cambia pero no se vacía en el móvil (como el celular); en la API, un texto vacío es inválido.

## Risks / Trade-offs

- [El género en `audit_logs`] → se comprueba en la implementación; si hace falta ocultarlo, se agrega una prueba y se avisa en el PR.
- [Carnés repetidos por error de digitación] → se aceptan hasta conocer las reglas de la liga (decisión del Product Owner).
