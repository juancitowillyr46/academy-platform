# Design: HU-02.16 Pantallas de editar datos y agregar acudiente

## Context

- Verificado: `players` usa `person_id` como clave; el `id` de la ficha es el mismo `personId` que pide `PATCH /people/{personId}`. No hace falta otro campo.
- Verificado: `CorrectPersonRequest(FirstName, LastName, DocumentType, DocumentNumber, BirthDate, Phone, Email)` (OWNER, ADMIN; campos `null` no cambian; 409 `DOCUMENT_ALREADY_EXISTS`, 409 `PERSON_MUST_BE_ADULT`); `ChangePlayerStatusRequest(Status)` (OWNER, ADMIN); `LinkGuardianRequest(ExistingGuardianId, FirstName, LastName, DocumentType, DocumentNumber, Phone, Email, Relationship, ReceivesNotifications)` (OWNER, ADMIN, STAFF; 201; celular obligatorio; 409 `GUARDIAN_ALREADY_LINKED`; `VALIDATION_ERROR` si el acudiente es menor o es el mismo jugador).
- La ficha (HU-02.15) tiene el menú «Más» (`player-actions-sheet`) y la sección Acudientes; `ProblemError` y `problemOf` ya dan `code` y `errors` de la respuesta.

## Goals / Non-Goals

**Goals:** criterio 5 en la API; formularios de editar y agregar acudiente en el móvil, según 6.5 y el rol.

**Non-Goals:** PPT, PEP y extranjero, celular y correo opcionales, «Ya está registrado» (HU-02.13, HU-02.14); editar datos del acudiente.

## Decisions

**Contrato**

| Método y ruta | Cambio | Roles |
|---|---|---|
| `GET /api/v1/tenants/{tenantId}/players/{playerId}` | Agrega `firstName` y `lastName` (después de `fullName`) | Todos |

Sin cambios, solo los usa el móvil: `PATCH /people/{personId}`, `PATCH /players/{playerId}` (`{ status }`), `POST /players/{playerId}/guardians` y sus errores actuales. Otra academia → 404 como hoy.

**API**
- `GetPlayerResponse` agrega `string FirstName, string LastName`; `GetPlayerHandler` ya los proyecta. Se regeneran `openapi/v1.json` y `packages/api-client`.

**Móvil**
- Rutas delgadas, fuera de `(tabs)` (sin barra inferior): `app/(app)/players/[playerId]/edit.tsx` y `app/(app)/players/[playerId]/guardians/new.tsx`. La ficha pasa de `players/[playerId].tsx` a `players/[playerId]/index.tsx`.
- `src/features/players/`:
  - `api.ts`: `useCorrectPerson`, `useChangeStatus`, `useLinkGuardian`; invalidan `["players", tenantId]`.
  - `screens/edit-player-screen.tsx`:
    - lee la ficha (`usePlayer`) y llena el formulario;
    - envía a `PATCH /people` solo los campos que cambiaron; si nada cambió, no lo llama;
    - si cambió el estado, luego `PATCH /players`. Si el primero funciona y el segundo falla, queda en la pantalla con «Los datos se guardaron, pero el estado no. Toca Guardar para reintentar» y el reintento solo envía el estado;
    - al terminar vuelve a la ficha con el mensaje «Datos guardados» (`notice.ts`).
  - `screens/add-guardian-screen.tsx`: tipo y número de documento, nombres, apellidos, celular (+57), parentesco (sin «El mismo jugador»), «Recibe avisos» (activado). Al guardar vuelve a la ficha.
  - `src/shared/ui/date-field`: campo de fecha de 6.5, compartido por toda la app. Se ve como un campo de texto con DD/MM/AAAA; al tocarlo abre el calendario nativo de `@react-native-community/datetimepicker` (Android: su diálogo; iPhone: calendario en una hoja con «Listo»), con fecha máxima hoy y mínima 1900 para el nacimiento; entrega `yyyy-MM-dd`.
  - `form.ts`: el celular (10 dígitos que empiezan por 3, enviado como `+57…`) y `formFailure`, que convierte un `ProblemError` en errores por campo: `VALIDATION_ERROR` por nombre de campo de `errors`; `DOCUMENT_ALREADY_EXISTS` y `GUARDIAN_ALREADY_LINKED` en el documento; `PERSON_MUST_BE_ADULT` en la fecha; un `VALIDATION_ERROR` sin campos (acudiente menor o el mismo jugador) y los demás, con el mensaje de `packages/domain` o su `detail`, arriba del botón.
  - `components/choice-field.tsx`: opciones en pastillas para tipo de documento, estado y parentesco (elegida en `primary-soft` con borde `primary` y marca, 6.5). `components/form-screen.tsx`: marco común («×» para cancelar y volver, título, campos, botón abajo).
  - `notice.ts`: mensaje de una vez («Datos guardados») que la ficha muestra unos segundos al volver.
  - El documento usa teclado numérico, salvo el pasaporte, que lleva letras.
- Validación local antes de enviar: obligatorios, fecha, celular de 10 dígitos que empieza por 3. Lo escrito queda en el estado de la pantalla; un error nunca la limpia.
- Entrada: «Editar datos» en «Más» solo para OWNER y ADMIN; «Agregar» en el título de Acudientes para OWNER, ADMIN y STAFF. El rol sale de `useActiveTenant().tenant.role`.

**Pruebas**
- `[Int]` en las pruebas de People: la ficha trae `firstName` y `lastName` para OWNER y VIEWER.
- `[M]` en el iPhone con Expo Go, con la lista del PR. Jest de rutas y errores siguen pasando; no se agregan pruebas de pantallas (6.3).

**Migración:** ninguna.

## Risks / Trade-offs

- [Dos llamadas al guardar, sin transacción] → el mensaje de falla parcial y el reintento solo del estado (criterio 2).
- [Dependencia nueva] → `@react-native-community/datetimepicker` es el módulo de Expo para el calendario nativo e incluido en Expo Go; se instaló con `npx expo install` (versión del SDK 58). En la web no hay calendario: la app web es Angular (después del piloto).
- [Mover la ruta de la ficha] → `/players/{id}` sigue siendo la misma URL; las pruebas de rutas lo confirman.
