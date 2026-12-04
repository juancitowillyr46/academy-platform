# HU-02.02 Registrar la autorización de datos
MVP · S · Depende de: HU-02.01

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-02-02-register-data-consent

**Descripción:** como owner, admin o staff, quiero registrar la autorización del acudiente para tratar los datos del menor, para cumplir la ley.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente vinculado al jugador menor, cuando registra la autorización GENERAL o IMAGES, entonces se guardan quién autoriza, sobre quién, propósito, versión del texto, canal y fecha → 201.
2. `[Int]` Dado un acudiente no vinculado al jugador, entonces responde 409 `GUARDIAN_NOT_LINKED`.
3. `[Int]` Dada una revocación, entonces se registra `revoked_at`; el registro no se borra. Revocar otra vez responde 200 sin cambios, aunque lleguen dos a la vez.
4. `[Int]` Dado un VIEWER, entonces no registra, ve ni revoca (403 `INSUFFICIENT_ROLE`); STAFF no revoca (403). La base también lo impide.
5. `[Int]` Dadas personas o autorizaciones de otra academia, entonces responde 404 y nada cambia.
6. `[Int]` Dadas personas o autorizaciones que no existen, entonces responde 404 `RESOURCE_NOT_FOUND`.
7. `[Int]` Dado un adulto (jugador o acudiente), entonces solo él autoriza por sí mismo; otra persona recibe 409 `GUARDIAN_NOT_LINKED`. Sin fecha de nacimiento se trata como adulto. Un menor no autoriza.
8. `[Int]` Dada una autorización vigente igual (titular, quien autoriza, propósito y versión), entonces responde 409 `CONSENT_ALREADY_EXISTS`, aunque lleguen dos a la vez.
9. `[Int]` Dada una autorización revocada, entonces se puede registrar de nuevo → 201.
10. `[Int]` Dada una persona, entonces la lista muestra sus autorizaciones vigentes y revocadas, paginada, la más reciente primero.
11. `[Int]` Dado un dato faltante o mal escrito, o el propósito HEALTH, entonces responde 400 `VALIDATION_ERROR` con el campo.
12. `[Int]` Dada una autorización guardada, entonces la base solo permite agregar `revoked_at` una vez; lo demás no cambia ni se borra.
13. `[Int]` Dados un registro y una revocación, entonces `audit_logs` guarda quién hizo cada uno.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/consents` (OWNER, ADMIN, STAFF) → 201 + `Location` (la lista del titular)
- Petición: `{ subjectPersonId, grantedByPersonId, purpose, policyVersion, channel }`
- `GET /api/v1/tenants/{tenantId}/consents?subjectPersonId=&page=&pageSize=` (OWNER, ADMIN, STAFF) → 200, lista paginada
- Cada autorización: `{ id, subjectPersonId, grantedByPersonId, purpose, policyVersion, channel, grantedAt, revokedAt }`
- `POST /api/v1/tenants/{tenantId}/consents/{consentId}/revoke` (OWNER, ADMIN) → 200 `{ id, revokedAt }`
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND` · 409 `GUARDIAN_NOT_LINKED` · 409 `CONSENT_ALREADY_EXISTS`

**Notas técnicas:** tabla `data_consents`. El móvil la registra en el mismo flujo del registro rápido (dos llamadas). La versión del texto es la que envía la app (hasta 20 caracteres), sin comprobarla. La fecha es la del servidor. HEALTH llega con HU-02.06; el soporte escaneado (`evidence_path`) queda vacío. Revocar solo guarda la fecha: no borra ni oculta datos.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `GUARDIAN_NOT_LINKED`, `CONSENT_ALREADY_EXISTS`; [5.4](../../data-model.md#54-diccionario-de-datos) (`data_consents`: RLS, índice único y trigger); [4.4](../../security.md#44-protección-de-datos-colombia) (quién autoriza); [9](../../open-questions.md) (representante legal, texto oficial y efecto de revocar); contrato de la [épica](README.md).
