# HU-02.01 Registrar jugador con su acudiente principal
MVP · M · Depende de: EP-01

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/players

**Descripción:** como owner, admin o staff, quiero registrar un jugador junto con su acudiente principal, para poder inscribirlo y cobrarle.

**Criterios de aceptación**
1. `[Int]` Dado un jugador con fecha de nacimiento y un acudiente nuevo, cuando registro, entonces se crean las dos personas, sus roles y el vínculo principal → 201. La fecha de ingreso es la de hoy en la zona horaria de la academia.
2. `[Int]` Dado un acudiente que ya existe en la academia (mismo tipo y número de documento, o `existingGuardianId`), entonces se reutiliza sin cambiar sus datos y no se duplica. Una persona que existe sin ser jugador también se reutiliza; solo si no tiene fecha de nacimiento se guarda la enviada.
3. `[Unit]` Dado un jugador sin fecha de nacimiento, entonces responde 400 `VALIDATION_ERROR`.
4. `[Int]` Dado un jugador adulto, cuando se registra como su propio acudiente (`SELF`), entonces se crea una sola persona con ambos roles.
5. `[Int]` Dado un VIEWER, cuando registra, entonces responde 403 `INSUFFICIENT_ROLE` y la base también lo impide. OWNER, ADMIN y STAFF pueden.
6. `[Int]` Dado un miembro de otra academia, o un `existingGuardianId` de otra academia, entonces responde 404 y nada cambia. El mismo documento puede existir en dos academias.
7. `[Int]` Dado un `existingGuardianId` que no existe o que no es acudiente, entonces responde 404 `RESOURCE_NOT_FOUND`.
8. `[Int]` Dado un jugador ya registrado, entonces responde 409 `DOCUMENT_ALREADY_EXISTS` y nada cambia.
9. `[Unit]` `[Int]` Dado un dato faltante o mal escrito, o una fecha de nacimiento futura, entonces responde 400 `VALIDATION_ERROR` con el campo. Documento y celular del acudiente nuevo son obligatorios; el correo es opcional.
10. `[Unit]` `[Int]` Dado un menor de 18 años como su propio acudiente, la misma persona como jugador y acudiente sin `SELF`, o un acudiente existente que se sabe menor, entonces responde 400 `VALIDATION_ERROR`.
11. `[Int]` Dados dos registros del mismo jugador a la vez, entonces uno responde 201, el otro 409 y queda un solo jugador. Con dos jugadores distintos y el mismo acudiente nuevo, ambos responden 201 y queda un solo acudiente.
12. `[Int]` Dado un fallo al guardar, entonces no queda ningún dato a medias.
13. `[Int]` Dado un registro, entonces `audit_logs` guarda el autor, la fecha y los campos, sin mostrar datos personales.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/players` (OWNER, ADMIN, STAFF) → 201 + `Location`
- Petición: `{ player: { firstName, lastName, birthDate, documentType, documentNumber }, guardian: { existingGuardianId | firstName, lastName, documentType, documentNumber, phone, email }, relationship }`. Con `SELF`, `guardian` va vacío.
- Respuesta: `{ playerId, guardianId, relationship, isPrimary: true }`
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `DOCUMENT_ALREADY_EXISTS` (jugador ya registrado)

**Notas técnicas:** tablas `people`, `players`, `guardians`, `guardian_links`. Todo en una transacción. El documento se guarda en mayúsculas, solo letras y números. No se pide la fecha de nacimiento del acudiente: su edad solo se revisa si ya está guardada. Desde HU-02.23 el acudiente principal necesita celular, también un jugador adulto que es su propio acudiente. No usar datos reales hasta terminar HU-02.02. `Location` apunta a la ficha de HU-02.08.
**Impacto en arquitectura:** el módulo People usa `Tenancy.Contracts` para saber la fecha de hoy de la academia.
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `DOCUMENT_ALREADY_EXISTS`; [5.4](../../data-model.md#54-diccionario-de-datos) (reglas de documento y RLS de las cuatro tablas); [4.4](../../security.md#44-protección-de-datos-colombia) (historial sin datos personales).
