# HU-02.13 Ampliar los documentos y el contacto de las personas
MVP · M · Depende de: HU-02.03, HU-02.04, HU-02.10, HU-02.19

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/mobile-players, openspec/specs/players

**Descripción:** como owner, admin o staff, quiero registrar personas con PPT, PEP o un documento de otro país, ver y cambiar el celular y el correo de un jugador, y agregar un acudiente sin celular cuando no recibe avisos, para atender a familias migrantes y no pedir datos que no hacen falta.

**Criterios de aceptación**
1. `[Unit]` `[Int]` Dado un registro, un vínculo o una corrección, entonces el tipo de documento acepta `CC`, `TI`, `RC`, `CE`, `PA`, `PPT`, `PEP` y `FOREIGN_ID`; otro valor responde 400 `VALIDATION_ERROR` con el campo.
2. `[Int]` Dada la ficha (`GET /players/{playerId}`), entonces trae el `phone` y el `email` del jugador; para un VIEWER, en `null` (como el documento).
3. `[Int]` Dado un acudiente nuevo que se vincula sin celular (HU-02.03), cuando no recibe avisos (`receivesNotifications` en `false`), entonces se vincula → 201; si recibe avisos, responde 400 `VALIDATION_ERROR` en `phone`.
4. `[Int]` Dado un acudiente ya registrado sin celular, cuando se vincula recibiendo avisos (HU-02.03) o se le activan los avisos (HU-02.04), entonces responde 409 `GUARDIAN_PHONE_REQUIRED` y nada cambia.
5. `[M]` En el móvil, la lista de tipo de documento (boceto 11b) ofrece los 8 tipos con su nombre ("Permiso por Protección Temporal", "Permiso Especial de Permanencia", "Documento de otro país") en editar datos personales y agregar acudiente; "Datos personales" de la ficha muestra "Celular" y "Correo" ("Sin registrar" si no hay) y se cambian en el boceto 8; en agregar acudiente, el celular solo es necesario si "Recibe los avisos de pago" está activo.

**Contrato**
- Sin rutas nuevas. Cambian:
  - `documentType` (todas las que lo reciben): agrega `PPT`, `PEP` y `FOREIGN_ID`.
  - `GET /api/v1/tenants/{tenantId}/players/{playerId}`: agrega `phone` y `email` del jugador (`null` para VIEWER).
  - `POST /api/v1/tenants/{tenantId}/players/{playerId}/guardians` (HU-02.03): `phone` es opcional si `receivesNotifications` es `false`.
  - `PATCH /api/v1/tenants/{tenantId}/players/{playerId}/guardians/{guardianId}` (HU-02.04): activar los avisos sin celular → 409.
- Errores nuevos: 409 `GUARDIAN_PHONE_REQUIRED`.

**Notas técnicas:** cambia el enum `DocumentType` y el `check` de `people.document_type` (migración); los datos guardados no cambian. La regla "no se registra dos veces el mismo documento" sigue igual, por tipo y número. `PATCH /people/{personId}` ya acepta y valida `phone` y `email`; por decisión del Product Owner (2026-12-06) el celular y el correo se cambian pero nunca se vacían, así que no hace falta distinguir "no se envió" de "se envió en `null`". Lo de inscribir (celular y correo del jugador al registrarlo, el celular obligatorio del principal, también si ya estaba registrado sin celular, boceto 12c) pasa a HU-02.17 con el flujo «Inscribir». Los avisos de pago salen por WhatsApp en el MVP (HU-07.01); si llegan los avisos por correo (`notify_channel`), la regla del celular pasa a "celular o correo según el canal". El documento de facturación del acudiente (`invoice_document_type`: CC, NIT, CE) no cambia aquí: se revisa en HU-06.01 con los tipos que acepta la DIAN. El celular y el correo de un menor son datos de un niño: opcionales y solo lo necesario (Ley 1581). Toca datos de menores: historia delicada.

**Impacto en arquitectura:** —
**Impacto en documentación:** [5.4 y 5.6](../../data-model.md) (valores de `people.document_type` y reglas de `phone`), [6.2](../../conventions.md) (código `GUARDIAN_PHONE_REQUIRED`) y [HU-06.01](../epic-06-e-invoicing/hu-06-01-configure-invoicing-provider.md) (tipos de documento de facturación).
