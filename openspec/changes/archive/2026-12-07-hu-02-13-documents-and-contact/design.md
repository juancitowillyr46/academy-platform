# Design: HU-02.13 Ampliar los documentos y el contacto de las personas

## Context

- Verificado:
  - `DocumentType { Cc, Ti, Rc, Ce, Pa }` en `PeopleEnums.cs`, guardado con `UpperSnakeEnumConverter`;
  - el `check` `ck_people_document_type` se genera desde el enum (`AuditColumns.InList`) y hoy es `('CC','TI','RC','CE','PA')`;
  - `PPT`, `PEP` y `FOREIGN_ID` (de `ForeignId`) son códigos válidos para el conversor.
- Verificado: `CorrectPersonRequest` ya acepta `Phone` (`^\+[0-9]{8,15}\z`) y `Email`, con `null` = no cambia. Por decisión del Product Owner no se vacían, así que el PATCH no cambia.
- Verificado:
  - `LinkGuardianValidator` exige `Phone` (`NotEmpty`) para un acudiente nuevo;
  - `ChangeGuardianLinkHandler` asigna `ReceivesNotifications` sin mirar el celular;
  - `people.phone` admite nulos.
- Verificado: `GetPlayerResponse` no trae el contacto del jugador; `PrivateData.IsVisible` (OWNER, ADMIN y STAFF) ya oculta el documento a VIEWER.
- No cambia: `RegisterPlayer` sigue exigiendo el celular del principal (pasa a HU-02.17, flujo 32).

## Goals / Non-Goals

**Goals:** criterios 1 a 5.

**Non-Goals:**
- celular y correo al inscribir, y el boceto 12c (HU-02.17);
- vaciar el celular o el correo;
- el documento de facturación (`invoice_document_type`, HU-06.01);
- avisos por correo (`notify_channel`).

## Decisions

**Contrato**

| Método y ruta | Cambio | Roles |
|---|---|---|
| `POST /players`, `POST /players/{playerId}/guardians`, `PATCH /people/{personId}` | `documentType` agrega `PPT`, `PEP`, `FOREIGN_ID` | Los de hoy |
| `GET /players/{playerId}` | Agrega `phone`, `email` (`null` para VIEWER) | Todos |
| `POST /players/{playerId}/guardians` | `phone` opcional si `receivesNotifications` es `false`; acudiente existente sin celular con avisos → 409 `GUARDIAN_PHONE_REQUIRED` | OWNER, ADMIN, STAFF |
| `PATCH /players/{playerId}/guardians/{guardianId}` | `receivesNotifications: true` sin celular → 409 `GUARDIAN_PHONE_REQUIRED` | OWNER, ADMIN |

Todas con prefijo `/api/v1/tenants/{tenantId}`. Otra academia → 404, como hoy.

**API**
- Enum: `Ppt`, `Pep`, `ForeignId`. La migración `ExpandDocumentTypes` cambia solo el `check` (drop y add) y es reversible. La migración la revisa el Product Owner.
- `GetPlayerResponse` agrega `string? Phone, string? Email` después de `DocumentNumber`, con el mismo `PrivateData.IsVisible` que el documento.
- `LinkGuardianValidator`: `Phone` es `NotEmpty` solo `When(x => x.ReceivesNotifications != false)`; el formato se valida siempre que venga.
- `LinkGuardianHandler`: con `ExistingGuardianId` o un documento ya registrado, si los avisos van activos y la persona no tiene celular, devuelve `Error("GUARDIAN_PHONE_REQUIRED", 409)` antes de crear el vínculo.
- `ChangeGuardianLinkHandler`: si `ReceivesNotifications == true` y antes estaba en `false` y el acudiente no tiene celular, devuelve el mismo 409 sin guardar.
- `packages/domain/src/errors/messages.ts`: «Para recibir los avisos de pago, el acudiente necesita un celular.»

**Móvil**
- `labels.ts`: `DOCUMENT_LABELS` con los 8 tipos y su detalle; la hoja compartida (HU-02.19) los lista.
- Ficha: «Celular» y «Correo» en «Datos personales» (no para VIEWER).
- `edit-player-screen` (boceto 8): campos opcionales celular (+57) y correo, enviados solo si cambiaron y nunca vacíos.
- `add-guardian-screen`: el « *» del celular depende del interruptor; `GUARDIAN_PHONE_REQUIRED` se muestra en el celular.

**Pruebas:** unitaria del validador de tipos (criterio 1). Integración en las pruebas de People para:
- registrar con PPT y corregir a FOREIGN_ID;
- el contacto en la ficha por rol;
- vincular sin celular;
- el 409 en los dos endpoints;
- la isolación.

El resto `[M]`.

**Migración:** `ALTER TABLE people DROP CONSTRAINT ck_people_document_type; ADD CONSTRAINT ... CHECK (document_type in (...8...))`. No toca RLS ni datos.

## Risks / Trade-offs

- [El conversor genera `FOREIGN_ID` de `ForeignId`] → la prueba de integración guarda y lee ese valor.
- [Un acudiente con avisos y sin celular ya existente] → hoy no puede existir (el celular era obligatorio); no se migra nada.
- [El 409 en el PATCH solo cuando cambia de `false` a `true`] → enviar `true` cuando ya estaba en `true` no cambia nada y responde 200, como hoy.
