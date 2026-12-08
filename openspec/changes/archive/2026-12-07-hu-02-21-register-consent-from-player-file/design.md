# Design: HU-02.21 Registrar la autorización de datos desde la ficha

## Context

- Verificado:
  - `RegisterConsentRequest(SubjectPersonId, GrantedByPersonId, Purpose, PolicyVersion, Channel)` en `POST /consents` (OWNER, ADMIN y STAFF);
  - `PolicyVersion` es texto libre que la API no comprueba (HU-02.02);
  - las reglas del acudiente vinculado, del mayor de edad y de una sola autorización activa ya están en la API.
- Verificado:
  - `SearchPlayers` ya calcula `hasActiveConsent` (GENERAL, sin revocar, de la academia) y lo deja en `null` para VIEWER, que no puede leer autorizaciones (RLS);
  - `GetPlayer` no lo trae.
- Verificado: `tenant_legal_profiles.data_policy_version` existe pero ninguna ruta lo expone. Por decisión del 2026-12-06 se usa un valor fijo «1.0» en `packages/domain` hasta resolver la sección 9 de `open-questions.md`.
- Depende de HU-02.19: «Datos del jugador» y el formato de la ficha.

## Goals / Non-Goals

**Goals:** criterios 1 a 5.

**Non-Goals:**
- revocar la autorización desde la ficha;
- otros propósitos (HEALTH, IMAGES);
- exponer `data_policy_version`;
- la autorización al inscribir (HU-02.17, flujo 32).

## Decisions

**Contrato** (prefijo `/api/v1/tenants/{tenantId}`)

| Método y ruta | Cambio | Roles |
|---|---|---|
| `GET /players/{playerId}` | Agrega `hasActiveConsent` (`bool \| null`, `null` para VIEWER) | Todos |
| `POST /consents` | Sin cambios; la app envía `purpose: GENERAL`, `policyVersion: "1.0"` y `channel: PAPER \| WHATSAPP` | OWNER, ADMIN, STAFF |

Errores de `POST /consents`: los de HU-02.02, sin cambios.

**API**
- `GetPlayerHandler` usa la misma subconsulta de `SearchPlayers` (GENERAL, `RevokedAt == null`, filtros de la academia).
  - Con VIEWER no se consulta la tabla y se devuelve `null`, porque RLS no se la deja leer.
  - Si al implementarlo conviene compartir la expresión entre los dos slices, se hace dentro del módulo.
- `GetPlayerResponse` agrega `bool? HasActiveConsent`.

**`packages/domain`:** `export const DATA_POLICY_VERSION = "1.0";` con un comentario que apunta a la sección 9 de `open-questions.md`.

**Móvil**
- `features/players/consent.ts`: `consentRequest(playerId, guardianId, channel)` arma el cuerpo. Es lo que prueba la unitaria del criterio 5.
- `components/consent-sheet.tsx` (boceto 5b):
  - «Quién la da» es un `SelectField` con la hoja compartida, con los acudientes de la ficha y el principal por defecto;
  - «Cómo la dio» usa `choice-field` (las pastillas quedan solo aquí, HU-02.19);
  - el botón «Registrar autorización»;
  - el error de la API va arriba del botón, con el mensaje de `packages/domain`.
- `api.ts`: `useRegisterConsent` invalida la ficha y la búsqueda (`["players", tenantId]`) y el resumen del inicio.
- Ficha: la fila «Autorización de datos» con «Sí» o «No» y, con «No», el ícono de lápiz para OWNER, ADMIN y STAFF. VIEWER no ve la fila (`hasActiveConsent === null`).

**Pruebas:**
- integración del criterio 1, más la autorización de otra academia, en las pruebas de People;
- unitaria (Jest) del criterio 5;
- el resto `[M]`.

## Desviaciones en la implementación

- «Cómo la dio» no trae una opción elegida: si se toca «Registrar autorización» sin elegir, la hoja pide «Elige cómo dio la autorización.» sin llamar a la API.
- El ícono solo aparece si el jugador tiene al menos un acudiente (incluido el vínculo SELF de un mayor), porque sin acudiente no hay quién la dé.
- El ícono nuevo es `EditIcon` (hoja con lápiz, como en el boceto 5).

## Risks / Trade-offs

- [La versión «1.0» no corresponde al texto que firmó la familia] → se acepta como decisión del Product Owner; queda abierta en la sección 9 de `open-questions.md`.
- [Un jugador mayor sin acudiente distinto] → su vínculo SELF aparece en «Quién la da» y la API ya valida que un mayor autorice por sí mismo.
