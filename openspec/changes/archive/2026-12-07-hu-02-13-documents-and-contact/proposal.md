Historia: [docs/backlog/epic-02-players-guardians/hu-02-13-documents-and-contact.md](../../../docs/backlog/epic-02-players-guardians/hu-02-13-documents-and-contact.md)

# Proposal: HU-02.13 Ampliar los documentos y el contacto de las personas

## Why

Las academias atienden familias migrantes con PPT, PEP o documentos de otro país, que hoy no se pueden registrar. La ficha no muestra el celular ni el correo del jugador. Además, un acudiente que no recibe avisos no debería necesitar celular.

## What Changes

- **Documentos:** `DocumentType` agrega `PPT`, `PEP` y `FOREIGN_ID` en todas las rutas que lo reciben (registrar, vincular, corregir). Una migración cambia el `check` de `people.document_type`; los datos guardados no cambian.
- **Ficha:** `GET /players/{playerId}` agrega el `phone` y el `email` del jugador, en `null` para VIEWER.
- **Vincular un acudiente nuevo** (HU-02.03): el celular solo es obligatorio si `receivesNotifications` no es `false`.
- **Acudiente ya registrado sin celular:** si se vincula recibiendo avisos (HU-02.03) o se le activan los avisos (HU-02.04), responde 409 `GUARDIAN_PHONE_REQUIRED` y nada cambia.
- **Móvil:**
  - la lista de 8 tipos de documento en la hoja compartida;
  - «Celular» y «Correo» en «Datos personales» de la ficha, que se editan en el boceto 8;
  - en agregar acudiente, celular obligatorio solo con «Recibe los avisos de pago».

## Capabilities

### New Capabilities
(ninguna)

### Modified Capabilities
- `players`: nuevos tipos de documento, contacto del jugador en la ficha, celular condicionado a los avisos y el error `GUARDIAN_PHONE_REQUIRED`.
- `mobile-players`: tipos de documento, celular y correo del jugador, y celular condicional en agregar acudiente.

## Impact

- **Módulo `People`:**
  - `DocumentType`;
  - `GetPlayer` (respuesta);
  - `LinkGuardian` (validador y handler);
  - `ChangeGuardianLink` (handler).
- **Base de datos:** migración del `check` `ck_people_document_type`, generada desde el enum (`AuditColumns.InList`).
- **Contrato:** `openapi/v1.json` y `packages/api-client` regenerados; el mensaje de `GUARDIAN_PHONE_REQUIRED` va en `packages/domain`.
- **Móvil:** `labels.ts`, la ficha, `edit-player-screen` y `add-guardian-screen`.
- **Documentación:** 5.4 y 5.6 de `data-model.md`, 6.2 de `conventions.md` y la nota en HU-06.01.
- **Delicada** (datos de menores): revisión del Product Owner en el PR.
