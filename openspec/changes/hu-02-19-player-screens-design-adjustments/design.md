# Design: HU-02.19 Ajustes de diseño de las pantallas de jugadores

## Context

- Verificado:
  - `players.joined_at` (date) existe y se llena al registrar;
  - `GetPlayerResponse` no lo trae;
  - `ChangePlayerStatusRequest(Status)` es el único cuerpo de `PATCH /players/{playerId}` (OWNER y ADMIN; `Status` obligatorio).
- Verificado:
  - `PickerSheet` (`features/academy/components`) ya tiene `options` y `search`, y lo usa `legal-profile-screen`;
  - `SelectField` está en `src/shared/ui`;
  - los formularios de jugadores usan `choice-field` (pastillas).
- HU-02.05 y HU-02.20 agregarán más campos al mismo PATCH; por eso el slice se generaliza aquí.

## Goals / Non-Goals

**Goals:** criterios 4 y 5 en la API; criterios 1–3 y 6–8 en el móvil.

**Non-Goals:**
- celular, correo, género, posición, pie, carné y autorización en la ficha (los traen HU-02.13, 02.05, 02.20 y 02.21);
- selección múltiple en la hoja (HU-02.05).

## Decisions

**Contrato**

| Método y ruta | Cambio | Roles |
|---|---|---|
| `GET /api/v1/tenants/{tenantId}/players/{playerId}` | Agrega `joinedAt` (fecha ISO) | Todos |
| `PATCH /api/v1/tenants/{tenantId}/players/{playerId}` | Cuerpo `{ status?, joinedAt? }`, al menos uno; respuesta `{ id, status }` sin cambios | OWNER, ADMIN |

Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND`.

**API**
- El slice `ChangePlayerStatus` se renombra `UpdatePlayer` (`UpdatePlayerRequest(PlayerStatus? Status, DateOnly? JoinedAt)`), con la misma ruta y los mismos roles. Así HU-02.05 y HU-02.20 solo agregan campos.
- Validador: al menos un campo (sin ninguno, el error va en `status`, como antes); `JoinedAt` ≤ hoy en la zona horaria de la academia (`IAcademyClock`, como la fecha de nacimiento).
- La regla «no anterior al nacimiento» va en el handler, que ya carga a la persona, y devuelve `VALIDATION_ERROR` en `joinedAt`.
  - Para que un error de negocio nombre su campo, `Error` (`Shared.Kernel`) agrega `Field` opcional y `ToProblem` lo pone en `errors`. No es una abstracción nueva: un campo opcional del mismo registro, sin cambio para los errores que ya existen (decidido al implementar, 2026-12-06).
- Mismo estado y misma fecha: 200 sin cambios ni auditoría, como hoy.

**Móvil**
- `PickerSheet` pasa a `src/shared/ui/picker-sheet`. Muestra el buscador si recibe `search` o si hay más de 10 `options`, filtrando sin tildes.
- Tipo de documento, parentesco y estado usan `SelectField` con `PickerSheet`; `choice-field` queda solo para la autorización.
- Buscar:
  - sin «Cancelar»;
  - fila sin aviso;
  - filtros `Activos | Todos | Sin autorización`, este último `withoutConsent=true`, oculto para VIEWER;
  - el aviso del inicio abre Buscar con ese filtro.
- Ficha:
  - `InfoSection` con ícono, «Editar» (OWNER y ADMIN) y la cuadrícula de dos columnas;
  - `«Sin registrar»` en `text-muted`.
- `edit-player-screen`: queda solo con los datos personales (boceto 8) y sin estado.
- Pantalla nueva `player-data-screen` (boceto 8b), ruta `players/[playerId]/player-data`:
  - «En la academia desde» (`DateField`, mínimo el nacimiento, máximo hoy) y estado;
  - una sola llamada `PATCH /players` con lo que cambió.
- «Más»: solo «Borrar».
- `FormScreen` muestra la nota de obligatorios cuando algún campo lleva « *».
- `InfoNote` acepta varios párrafos.
- Se ajustan las etiquetas de `legal-profile-screen`.

**Pruebas:** integración para los criterios 4 y 5 en las pruebas de People (y la isolación de `joinedAt`); el resto `[M]` (6.3). Las pruebas existentes de `ChangePlayerStatus` se renombran con el slice y se actualizan sus filas en `docs/test-inventory.md`.

## Risks / Trade-offs

- [El renombre del slice toca pruebas existentes] → solo se renombran archivos y clases; el comportamiento de `status` no cambia y las pruebas siguen pasando.
- [El buscador filtra con más de 10 opciones] → hoy ninguna lista de jugadores llega a 10; el municipio ya usa `search`.


## Ajustes de la prueba en el celular (2026-12-07)

- **Formatos:** funciones puras en `packages/domain` para fecha, celular y documento. El campo de celular agrupa al escribir; al enviar se siguen quitando los espacios (`toPhone`). Editar datos compara el celular con y sin cambios por sus dígitos.
- **Puntos:** solo si el número es todo dígitos y el tipo no es `PA` ni `FOREIGN_ID`.
- **Letras:** se calculan sobre las filas cargadas, por sección. Con paginación, pueden aparecer al cargar la página siguiente.
- **Inicio:** se quitan el aviso, su conteo en `home/api.ts` y el parámetro `filter` de la ruta de Buscar.
- **API:** solo `firstName` y `lastName` en `GET /players`; lo de acudientes va en HU-02.14.

- **Estados vacíos:** `EmptyState` (`shared/ui/screen-state`), que ya existe, recibe ícono y, si aplica, un botón; no se crea otro componente.

## Ficha en una columna (2026-12-07)

- Acudientes antes de los datos; `DataCell` ocupa la fila y recibe una acción a la derecha.
- `contact-button.tsx` reúne llamar, WhatsApp y correo para las filas de acudiente y las fichas.
- `SectionTitle.icon` pasa a opcional; las demás pantallas conservan su ícono.
