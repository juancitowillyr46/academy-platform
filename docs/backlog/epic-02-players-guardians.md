# EP-02 — Personas: jugadores y acudientes

**Estado:** Pendiente · **Prioridad:** MVP · **Esfuerzo:** 4 S + 1 M

**Descripción**
Registrar jugadores y sus acudientes cumpliendo la protección de datos de menores.
- **Incluye:** registrar jugador con acudiente principal, autorización de datos, buscar, acudiente adicional, cambiar el principal.
- **No incluye:** posiciones, salud, anonimización (Post-MVP).

**Criterios de aceptación**
- Juan y Sofía quedan registrados con María como acudiente principal y Andrés como secundario.
- Cada menor tiene su autorización GENERAL registrada.
- Un acudiente no se duplica si ya existe en la academia con el mismo documento.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| POST | `/api/v1/tenants/{tenantId}/players` | HU-02.01 |
| GET | `/api/v1/tenants/{tenantId}/players` · `/players/{playerId}` | HU-02.08 |
| POST | `/api/v1/tenants/{tenantId}/consents` | HU-02.02 |
| POST | `/api/v1/tenants/{tenantId}/players/{playerId}/guardians` | HU-02.03 |
| PATCH | `/api/v1/tenants/{tenantId}/players/{playerId}/guardians/{guardianId}` | HU-02.04 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| HU-02.01 | Registrar jugador con su acudiente principal | MVP | M | EP-01 | Pendiente |
| HU-02.02 | Registrar la autorización de datos | MVP | S | HU-02.01 | Pendiente |
| HU-02.08 | Buscar y ver jugadores | MVP | S | HU-02.01 | Pendiente |
| HU-02.03 | Vincular un acudiente adicional | MVP | S | HU-02.01 | Pendiente |
| HU-02.04 | Cambiar el acudiente principal | MVP | S | HU-02.03 | Pendiente |
| HU-02.05 | Registrar posiciones y pie dominante | Post-MVP | S | HU-02.01 | Pendiente |
| HU-02.06 | Registrar datos de salud | Post-MVP | M | HU-02.02 | Pendiente |
| HU-02.07 | Anonimizar una persona a solicitud | Post-MVP | M | HU-02.01 | Pendiente |

## HU-02.01 Registrar jugador con su acudiente principal
MVP · M · Depende de: EP-01 · Pendiente

**Descripción:** como admin o staff, quiero registrar un jugador junto con su acudiente principal, para poder inscribirlo y cobrarle.

**Criterios de aceptación**
1. `[Int]` Dado un jugador con fecha de nacimiento y un acudiente nuevo, cuando registro, entonces se crean las dos personas, sus roles y el vínculo principal → 201.
2. `[Int]` Dado un acudiente que ya existe en la academia (mismo tipo y número de documento), entonces se reutiliza y no se duplica.
3. `[Unit]` Dado un jugador sin fecha de nacimiento, entonces responde 400 `VALIDATION_ERROR`.
4. `[Int]` Dado un jugador adulto, cuando se registra como su propio acudiente (`SELF`), entonces se crea una sola persona con ambos roles.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/players` → 201 + `Location`
- Petición: `{ player: { firstName, lastName, birthDate, documentType, documentNumber }, guardian: { existingGuardianId | firstName, lastName, documentType, documentNumber, phone, email }, relationship }`
- Respuesta: `{ playerId, guardianId, relationship, isPrimary: true }`
- Errores: 400 `VALIDATION_ERROR` · 409 `DOCUMENT_ALREADY_EXISTS` (jugador ya registrado)

**Notas técnicas:** tablas `people`, `players`, `guardians`, `guardian_links`. Todo en una transacción.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../conventions.md#62-api-rest)): `DOCUMENT_ALREADY_EXISTS`.

## HU-02.02 Registrar la autorización de datos
MVP · S · Depende de: HU-02.01 · Pendiente

**Descripción:** como admin o staff, quiero registrar la autorización del acudiente para tratar los datos del menor, para cumplir la ley.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente vinculado al jugador, cuando registra la autorización GENERAL, entonces se guardan quién autoriza, sobre quién, propósito, versión del texto, canal y fecha → 201.
2. `[Int]` Dado un acudiente no vinculado al jugador, entonces responde 409 `GUARDIAN_NOT_LINKED`.
3. `[Int]` Dada una revocación, entonces se registra `revoked_at`; el registro no se borra.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/consents` → 201
- Petición: `{ subjectPersonId, grantedByPersonId, purpose, policyVersion, channel }`
- `POST /api/v1/tenants/{tenantId}/consents/{consentId}/revoke` → 200
- Errores: 400 `VALIDATION_ERROR` · 409 `GUARDIAN_NOT_LINKED`

**Notas técnicas:** tabla `data_consents`. El móvil la registra en el mismo flujo del registro rápido (dos llamadas).
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../conventions.md#62-api-rest)): `GUARDIAN_NOT_LINKED`.

## HU-02.08 Buscar y ver jugadores
MVP · S · Depende de: HU-02.01 · Pendiente

**Descripción:** como miembro, quiero buscar un jugador y ver su ficha resumida, para encontrarlo rápido en la cancha.

**Criterios de aceptación**
1. `[Int]` Dada una búsqueda por nombre o documento (sin distinguir mayúsculas ni tildes), entonces devuelve la lista paginada.
2. `[Int]` Dado un filtro por estado, entonces solo devuelve jugadores en ese estado.
3. `[Int]` Dada la ficha de un jugador, entonces incluye sus acudientes (principal primero) y su saldo pendiente.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/players?search=&status=&page=&pageSize=` → 200, lista paginada `{ id, fullName, birthDate, status, primaryGuardianName }`
- `GET /api/v1/tenants/{tenantId}/players/{playerId}` → 200 `{ id, fullName, birthDate, documentType, documentNumber, status, guardians: [{ id, fullName, phone, relationship, isPrimary }], balance: { pending, overdue } }`
- Errores: 404

**Notas técnicas:** `balance` usa `v_charge_balances`; hasta EP-05 devuelve 0.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

## HU-02.03 Vincular un acudiente adicional
MVP · S · Depende de: HU-02.01 · Pendiente

**Descripción:** como admin, quiero agregar un segundo acudiente a un jugador, para que también pueda pagar y recibir avisos.

**Criterios de aceptación**
1. `[Int]` Dado un jugador con acudiente principal, cuando vinculo otro, entonces queda con `isPrimary = false` → 201.
2. `[Int]` Dado un acudiente ya vinculado al mismo jugador, entonces responde 409 `GUARDIAN_ALREADY_LINKED`.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/players/{playerId}/guardians` → 201
- Petición: `{ existingGuardianId | firstName, lastName, documentType, documentNumber, phone, email, relationship, receivesNotifications }`
- Errores: 400 `VALIDATION_ERROR` · 409 `GUARDIAN_ALREADY_LINKED`

**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../conventions.md#62-api-rest)): `GUARDIAN_ALREADY_LINKED`.

## HU-02.04 Cambiar el acudiente principal
MVP · S · Depende de: HU-02.03 · Pendiente

**Descripción:** como admin, quiero cambiar quién es el acudiente principal, para que los nuevos cobros salgan a su nombre.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente secundario, cuando lo marco como principal, entonces el anterior pasa a secundario en la misma operación (siempre hay un solo principal).
2. `[Int]` Dados cobros pendientes, entonces conservan su responsable anterior; los nuevos cobros usan el nuevo principal.

**Contrato**
- `PATCH /api/v1/tenants/{tenantId}/players/{playerId}/guardians/{guardianId}` → 200
- Petición: `{ isPrimary: true }` (también `relationship`, `receivesNotifications`)
- Errores: 404

**Impacto en arquitectura:** —
**Impacto en documentación:** —

## HU-02.05 Registrar posiciones y pie dominante
Post-MVP · S · Depende de: HU-02.01 · Pendiente — *por refinar*

**Descripción:** como entrenador, quiero registrar posiciones y pie dominante, para conocer el perfil del jugador. Una posición principal y varias secundarias; pie RIGHT, LEFT o BOTH.

## HU-02.06 Registrar datos de salud
Post-MVP · M · Depende de: HU-02.02 · Pendiente — *por refinar*

**Descripción:** como admin, quiero registrar datos de salud con autorización HEALTH, para atender emergencias. Visibles solo para OWNER y ADMIN.

## HU-02.07 Anonimizar una persona a solicitud
Post-MVP · M · Depende de: HU-02.01 · Pendiente — *por refinar*

**Descripción:** como owner, quiero anonimizar a una persona que lo solicita, para cumplir la ley sin perder la historia contable (`anonymized_at` en lugar de borrar).
