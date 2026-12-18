# HU-02.10 Corregir los datos de una persona
MVP · S · Depende de: HU-02.01

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/players

**Descripción:** como owner o admin, quiero corregir los datos de un jugador o un acudiente, para arreglar lo que se registró mal.

**Criterios de aceptación**
1. `[Int]` Dado un jugador o un acudiente, cuando corrijo nombres, apellidos, documento, fecha de nacimiento, celular o correo, entonces se guardan → 200; lo que no se envía no cambia. El documento se guarda en mayúsculas.
2. `[Int]` Dado el documento de otra persona de la academia, entonces responde 409 `DOCUMENT_ALREADY_EXISTS` y nada cambia, aunque lleguen dos correcciones a la vez.
3. `[Int]` Dada una fecha de nacimiento que vuelve menor de edad a quien es acudiente de alguien (también de sí mismo) o dio autorizaciones vigentes, entonces responde 409 `PERSON_MUST_BE_ADULT` y nada cambia.
4. `[Unit]` `[Int]` Dado un dato mal escrito, vacío, una fecha futura o anterior a 1900, o una petición sin datos, entonces responde 400 `VALIDATION_ERROR` con el campo. Ningún dato se puede vaciar.
5. `[Int]` Dado un STAFF o VIEWER, entonces responde 403 `INSUFFICIENT_ROLE`. OWNER y ADMIN pueden.
6. `[Int]` Dada una persona de otra academia, entonces responde 404 y nada cambia.
7. `[Int]` Dada una persona que no existe, o que no es jugador ni acudiente, entonces responde 404 `RESOURCE_NOT_FOUND`.
8. `[Int]` Dadas dos correcciones a la vez de campos distintos, entonces se guardan las dos; si es el mismo campo, gana la última.
9. `[Int]` Dado un fallo al guardar, entonces nada cambia.
10. `[Int]` Dada una corrección, entonces `audit_logs` guarda el autor, la fecha y los nombres de los campos cambiados, sin sus valores.
11. `[Int]` Dado un jugador, cuando corrijo su fecha de nacimiento con una posterior a su fecha de ingreso, entonces responde 400 `VALIDATION_ERROR` en `birthDate` y nada cambia (HU-00.13).

**Contrato**
- `PATCH /api/v1/tenants/{tenantId}/people/{personId}` (OWNER, ADMIN) → 200
- Petición: `{ firstName, lastName, documentType, documentNumber, birthDate, phone, email }`. Todos opcionales, al menos uno; ninguno vacío.
- Respuesta: `{ id, firstName, lastName, documentType, documentNumber, birthDate, phone, email }`
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `DOCUMENT_ALREADY_EXISTS` · 409 `PERSON_MUST_BE_ADULT`

**Notas técnicas:** mismos formatos que HU-02.01. La base sigue dejando modificar personas a STAFF, porque HU-02.01 completa la fecha de nacimiento de un adulto que se inscribe como jugador.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `PERSON_MUST_BE_ADULT`.
