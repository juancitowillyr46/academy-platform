# HU-02.13 Ampliar los documentos y el contacto de las personas
MVP · M · Depende de: HU-02.04, HU-02.10, HU-02.16, HU-02.17

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner, admin o staff, quiero registrar personas con PPT, PEP o un documento de otro país, y guardar el celular y el correo de un jugador solo si los hay, para atender a familias migrantes y no pedir datos que no hacen falta.

**Criterios de aceptación**
1. `[Unit]` `[Int]` Dado un registro, un vínculo o una corrección, entonces el tipo de documento acepta `CC`, `TI`, `RC`, `CE`, `PA`, `PPT`, `PEP` y `FOREIGN_ID`; otro valor responde 400 `VALIDATION_ERROR` con el campo.
2. `[Int]` Dado un jugador nuevo (HU-02.01), cuando se envían su celular o su correo, entonces se guardan; son opcionales y mal escritos responden 400 `VALIDATION_ERROR` con el campo.
3. `[Int]` Dada una corrección (HU-02.10), cuando el celular o el correo se envían en `null`, entonces quedan vacíos; si no se envían, no cambian.
4. `[Int]` Dado un acudiente nuevo que se vincula sin celular (HU-02.03), cuando no recibe avisos (`receivesNotifications` en `false`), entonces se vincula → 201; si recibe avisos, responde 400 `VALIDATION_ERROR` en `phone`.
5. `[Int]` Dado el acudiente principal nuevo de HU-02.01, entonces su celular sigue siendo obligatorio, porque recibe los avisos.
6. `[Int]` Dado un acudiente ya registrado sin celular, cuando se vincula recibiendo avisos (HU-02.03) o se le activan los avisos (HU-02.04), entonces responde 409 `GUARDIAN_PHONE_REQUIRED` y nada cambia.
7. `[Int]` Dado un acudiente que recibe avisos de algún jugador, cuando se deja vacío su celular (HU-02.10), entonces responde 409 `GUARDIAN_PHONE_REQUIRED` y nada cambia.
8. `[M]` En el móvil, las pantallas de inscribir, corregir datos y agregar acudiente (HU-02.16, HU-02.17) ofrecen los tipos de documento nuevos y el celular y el correo opcionales; "Recibe los avisos de pago" solo se activa cuando hay celular.

**Contrato**
- Sin rutas nuevas. Cambian:
  - `POST /api/v1/tenants/{tenantId}/players` (HU-02.01): `player` admite `phone` y `email`, opcionales.
  - `POST /api/v1/tenants/{tenantId}/players/{playerId}/guardians` (HU-02.03): `phone` es opcional si `receivesNotifications` es `false`.
  - `PATCH /api/v1/tenants/{tenantId}/people/{personId}` (HU-02.10): `phone` y `email` en `null` los dejan vacíos.
  - `documentType` (todas): agrega `PPT`, `PEP` y `FOREIGN_ID`.
- Errores nuevos: 409 `GUARDIAN_PHONE_REQUIRED`.

**Notas técnicas:** cambia el enum `DocumentType` y el `check` de `people.document_type` (migración); los datos guardados no cambian. La regla "no se registra dos veces el mismo documento" sigue igual, por tipo y número. Distinguir "no se envió" de "se envió en `null`" en la corrección lo decide el diseño. Los avisos de pago salen por WhatsApp en el MVP (HU-07.01); si llegan los avisos por correo (`notify_channel`), la regla del celular pasa a "celular o correo según el canal". El documento de facturación del acudiente (`invoice_document_type`: CC, NIT, CE) no cambia aquí: se revisa en HU-06.01 con los tipos que acepta la DIAN. El celular y el correo de un menor son datos de un niño: opcionales y solo lo necesario (Ley 1581).

**Impacto en arquitectura:** —
**Impacto en documentación:** [5.4 y 5.6](../../data-model.md) (valores de `people.document_type` y reglas de `phone`), [6.2](../../conventions.md) (código `GUARDIAN_PHONE_REQUIRED`) y [HU-06.01](../epic-06-e-invoicing/hu-06-01-configure-invoicing-provider.md) (tipos de documento de facturación).
