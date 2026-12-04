## Context

Comprobado en Supabase local con una tabla temporal: la FK compuesta rechaza personas de otra academia; sin índice se duplican; con el índice parcial no, y se puede autorizar de nuevo tras revocar; ninguna academia del seed tiene `data_policy_version`. Sin comprobar: la API, RLS, la concurrencia y la validez legal.

## Goals / Non-Goals

**Goals:** constancia inalterable de quién autorizó qué y cuándo.

**Non-Goals:** comprobar la versión del texto, HEALTH, efectos de la revocación.

## Contrato

- `POST /api/v1/tenants/{tenantId}/consents` (Bearer; OWNER, ADMIN, STAFF), `{ subjectPersonId, grantedByPersonId, purpose, policyVersion, channel }` → 201 + `Location: .../consents?subjectPersonId={id}` con la autorización.
- `GET .../consents?subjectPersonId&page&pageSize` (OWNER, ADMIN, STAFF) → 200, página de `{ id, subjectPersonId, grantedByPersonId, purpose, policyVersion, channel, grantedAt, revokedAt }`.
- `POST .../consents/{consentId}/revoke` (OWNER, ADMIN) → 200 `{ id, revokedAt }`.
- 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND` · 409 `GUARDIAN_NOT_LINKED` · 409 `CONSENT_ALREADY_EXISTS`.

## Decisions

- **Quién autoriza:** titular menor (con fecha de nacimiento) → otra persona vinculada como su acudiente y que no se sepa menor; si no, 409 `GUARDIAN_NOT_LINKED`. Titular adulto o sin fecha → él mismo; si no, el mismo 409. La edad usa la fecha de la academia (`IAcademyClock`).
- **Reglas de la petición:** ids obligatorios; `purpose` GENERAL o IMAGES; `policyVersion` de 1 a 20 letras, números, punto, guion o guion bajo; `channel` APP, PAPER o WHATSAPP. `granted_at` es la hora del servidor.
- **Repetidas:** índice único parcial `(tenant_id, subject_person_id, granted_by_person_id, purpose, policy_version) where revoked_at is null`; `23505` → 409.
- **Revocar:** EF cambia `revoked_at` y el interceptor audita. Si ya estaba, 200 con la fecha guardada. Si otra petición se adelantó, el trigger lo rechaza (`AP004`) y se devuelve la fecha guardada.
- **Trigger `guard_data_consent`** (`before update`): solo `revoked_at` puede pasar de vacío a una fecha; además se permiten las columnas de auditoría. `app_api` no tiene `DELETE`. Alternativa descartada: permisos por columna, que no impiden cambiar la fecha ya guardada.
- **RLS:** leen e insertan OWNER, ADMIN y STAFF; actualizan OWNER y ADMIN. VIEWER no ve filas.
- **Errores de persona:** titular o quien autoriza inexistente o de otra academia → 404. La lista responde 404 si el titular no existe.

## Archivos

- `Modules/People/Features/{RegisterConsent,ListConsents,RevokeConsent}/*`, `Persistence/DataConsent.cs`, `PeopleEnums.cs`, `PeopleModule.cs`.
- `database/policies/data_consents.sql`, `database/functions/guard_data_consent.sql`.

## Migration Plan

Una migración `AddDataConsents`: tabla, FK, índice, RLS, políticas y trigger. `Down` los quita.

## Risks / Trade-offs

- [Un acudiente vinculado puede no ser el representante legal] → pendiente legal.
- [La versión del texto no se comprueba] → pendiente antes de datos reales.
- [Un adulto sin fecha de nacimiento se trata como adulto] → aceptado.
- [Un menor que cumple 18 debe autorizar por sí mismo; la anterior sigue guardada] → pendiente legal.
