# HU-02.03 Vincular un acudiente adicional
MVP · S · Depende de: HU-02.01

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-02-03-link-additional-guardian

**Descripción:** como owner, admin o staff, quiero agregar otro acudiente a un jugador, para que también pueda pagar y recibir avisos.

**Criterios de aceptación**
1. `[Int]` Dado un jugador con acudiente principal, cuando vinculo otro, entonces queda con `isPrimary = false` → 201, y el principal no cambia.
2. `[Int]` Dado un acudiente ya vinculado al mismo jugador, aunque sea el principal, entonces responde 409 `GUARDIAN_ALREADY_LINKED` y nada cambia.
3. `[Int]` Dada una persona que ya existe (mismo documento o `existingGuardianId`), entonces se reutiliza sin cambiar sus datos y no se duplica.
4. `[Int]` Dado un VIEWER, entonces responde 403 `INSUFFICIENT_ROLE` y la base también lo impide. OWNER, ADMIN y STAFF pueden.
5. `[Int]` Dado un miembro, un jugador o un `existingGuardianId` de otra academia, entonces responde 404 y nada cambia.
6. `[Int]` Dado un jugador que no existe, o un `existingGuardianId` que no existe o no es acudiente, entonces responde 404 `RESOURCE_NOT_FOUND`.
7. `[Unit]` `[Int]` Dado un dato faltante o mal escrito, o `existingGuardianId` junto con datos de la persona, entonces responde 400 `VALIDATION_ERROR` con el campo.
8. `[Unit]` `[Int]` Dado `SELF`, la misma persona como jugador y acudiente, o un acudiente que se sabe menor de 18 años, entonces responde 400 `VALIDATION_ERROR`.
9. `[Int]` Dado `receivesNotifications` en `false`, entonces se guarda así; si no se envía, queda en `true`.
10. `[Int]` Dado un jugador inactivo o graduado, entonces también se puede vincular.
11. `[Int]` Dadas dos peticiones iguales a la vez, entonces una responde 201, la otra 409 y queda un solo vínculo.
12. `[Int]` Dado un fallo al guardar, entonces no queda ningún dato a medias.
13. `[Int]` Dado un vínculo, entonces `audit_logs` guarda el autor y la fecha, sin mostrar datos personales.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/players/{playerId}/guardians` (OWNER, ADMIN, STAFF) → 201 + `Location` (ficha del jugador)
- Petición: `{ existingGuardianId | firstName, lastName, documentType, documentNumber, phone, email, relationship, receivesNotifications }`. `relationship` es obligatorio; `email` y `receivesNotifications` son opcionales.
- Respuesta: `{ playerId, guardianId, relationship, isPrimary: false, receivesNotifications }`
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `GUARDIAN_ALREADY_LINKED`

**Notas técnicas:** mismas reglas de datos que HU-02.01. Todo en una transacción. Quitar un vínculo es HU-02.09.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `GUARDIAN_ALREADY_LINKED`.
