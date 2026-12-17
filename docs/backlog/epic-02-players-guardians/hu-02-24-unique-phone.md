# HU-02.24 Celular único por acudiente
MVP · M · Depende de: HU-02.13, HU-02.22, HU-02.23, HU-04.12

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/players · openspec/specs/mobile-players

**Descripción:** como owner, admin o staff, quiero que dos acudientes de la academia no puedan tener el mismo celular y que todo acudiente tenga uno, para que cada aviso llegue a la persona correcta. Un jugador sí puede repetir un celular, por ejemplo el de su mamá.

**Criterios de aceptación**
1. `[Int]` Dada una inscripción, cuando quien queda como acudiente usa el celular de otro acudiente, entonces responde 409 `GUARDIAN_PHONE_ALREADY_EXISTS` en `guardian.phone` (`player.phone` si es su propio acudiente) y no se registra nada.
2. `[Int]` Dado un jugador, cuando le agrego un acudiente nuevo, o una persona que aún no lo es, y su celular (enviado o guardado) es el de otro acudiente, entonces responde 409 `GUARDIAN_PHONE_ALREADY_EXISTS` en `phone` y nada cambia.
3. `[Int]` Dado un acudiente, cuando cambio su celular por el de otro acudiente, entonces responde 409 `GUARDIAN_PHONE_ALREADY_EXISTS` en `phone` y nada cambia. Guardar su mismo celular o cambiar otros datos responde 200, aunque el número ya esté repetido.
4. `[Int]` Dado un jugador que no es acudiente, entonces puede tener el celular de un acudiente o de otro jugador, al inscribirlo y al corregirlo. Dos hermanos con la misma acudiente se inscriben.
5. `[Int]` Dados dos registros a la vez, repetidos al menos 20 veces, con acudientes distintos y el mismo celular, entonces uno responde 201, el otro 409 `GUARDIAN_PHONE_ALREADY_EXISTS`, y queda un solo acudiente con ese número. Nunca 500.
6. `[Int]` Dado el celular de un acudiente de otra academia, o de uno borrado, entonces se puede usar.
7. `[Int]` Dado un acudiente nuevo sin celular, cuando lo agrego, entonces responde 400 `VALIDATION_ERROR` en `phone`, aunque no reciba avisos.
8. `[Int]` Dado un acudiente ya registrado sin celular, cuando lo agrego a otro jugador, entonces responde 409 `GUARDIAN_PHONE_REQUIRED` y nada cambia, aunque no reciba avisos.
9. `[M]` En «Agregar acudiente», el celular está siempre marcado como obligatorio y el interruptor de avisos ya no dice «Necesita el celular».
10. `[M]` En «Inscribir», «Agregar acudiente», «Editar acudiente» y «Editar datos», al dejar de escribir el celular (400 ms, como el documento) sale «Ese celular ya es de otro acudiente.» debajo del campo y el botón no envía hasta cambiarlo; si el número guardado no está en el formulario, el aviso sale encima del botón al guardar (bocetos 9b y 24).
11. `[Int]` Dado un celular, cuando owner, admin o staff consulta si está en uso, entonces responde `{ inUse: true }` solo si es de otro acudiente vigente de la academia; no cuentan los jugadores, los borrados, otra academia ni la persona de `exceptPersonId`. No dice de quién es. VIEWER recibe 403; un celular mal escrito, 400 `VALIDATION_ERROR`; con el token de la academia A no se ven los acudientes de B.
12. `[Int]` Dada la búsqueda por documento, entonces devuelve `phoneEnding` (los últimos 4 dígitos, o `null` sin celular) en vez del celular completo.
13. `[M]` Todo campo de texto de esas cuatro pantallas tiene su texto de ejemplo: Nombres y Apellidos «Como en su documento», número de documento «Sin puntos ni espacios», celular «10 dígitos, empieza por 3», correo «nombre@correo.com», carné «Número del carné» y fechas «dd/mm/aaaa». La tarjeta de persona registrada dice «Celular terminado en 0101» (boceto 12b).

**Contrato**
- Cambian:
  - `POST /api/v1/tenants/{tenantId}/players` (HU-02.01) y `POST /players/{playerId}/guardians` (HU-02.03): 409 `GUARDIAN_PHONE_ALREADY_EXISTS`.
  - `POST /players/{playerId}/guardians`: todo acudiente nuevo necesita celular efectivo (guardado o enviado). Se acepta `phone: null` para una persona existente que ya tiene celular. Sin celular efectivo responde 400 `VALIDATION_ERROR` en `phone`; si se envía, el validador comprueba su formato.
  - `PATCH /api/v1/tenants/{tenantId}/people/{personId}` (HU-02.10): 409 `GUARDIAN_PHONE_ALREADY_EXISTS`.
- `GET /api/v1/tenants/{tenantId}/guardians/phone-in-use?phone=%2B573101111111&exceptPersonId={uuid?}` → 200 `{ "inUse": bool }` (OWNER, ADMIN, STAFF).
- `GET /people/by-document`: `exact.phone` y `otherTypes[].phone` se reemplazan por `phoneEnding`. Es un cambio de contrato.
- Errores nuevos: 409 `GUARDIAN_PHONE_ALREADY_EXISTS`. El mensaje no dice de quién es el número.

**Notas técnicas:** decisión del Product Owner (2026-12-16): el celular es único entre acudientes, no entre personas; los jugadores lo pueden repetir. La regla se comprueba en la API, sin índice único; un índice normal en `(tenant_id, phone)` limita los bloqueos de la transacción serializable al número consultado: quién es acudiente está en `guardians` y el celular en `people`. Las tres operaciones la comprueban dentro de una transacción serializable con reintento. Los duplicados y los acudientes sin celular ya guardados no se tocan. Reemplaza los criterios 3 y 4 de HU-02.13 en lo que permitían un acudiente sin celular cuando no recibe avisos. El endpoint de consulta usa la misma consulta de `PersonQueries` que la regla al guardar. La API sigue respondiendo 409 al guardar, porque dos registros pueden llegar a la vez. El riesgo de probar números es el mismo que ya existe con el documento, solo dentro de la academia (minimización, Ley 1581). Datos personales: historia delicada.

**Bocetos:** aprobados por el Product Owner el 2026-12-16 durante la prueba en el celular: 8, 9, 9b (nuevo), 10b, 11, 11c, 11d, 12, 12b–12g y 24 (punto 7).

**Impacto en arquitectura:** —
**Impacto en documentación:** [5.4 y 5.5](../../data-model.md) (reglas de `phone`) y [6.2](../../conventions.md) (código `GUARDIAN_PHONE_ALREADY_EXISTS`).

- [6.5](../../conventions.md): todo campo de texto o de lista lleva un texto de ejemplo que dice cómo escribir el dato, nunca un dato inventado; fechas en minúscula, dd/mm/aaaa.
- Contrato de `by-document` en el [README de EP-02](README.md).
- [open-questions.md](../../open-questions.md): VIEWER ve los celulares de los acudientes en `GET /players/{id}`; revisar con los permisos de VIEWER.
