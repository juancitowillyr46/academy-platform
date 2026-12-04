Historia: docs/backlog/epic-02-players-guardians/hu-02-10-edit-person.md

## Why

HU-02.10 Corregir los datos de una persona: owner o admin arreglan lo que se registró mal de un jugador o un acudiente.

## What Changes

- `PATCH /people/{personId}` (OWNER, ADMIN): corrige nombres, apellidos, documento, fecha de nacimiento, celular y correo. Lo que no se envía no cambia; nada se puede vaciar.
- Documento repetido → 409 `DOCUMENT_ALREADY_EXISTS`. Una fecha que vuelve menor a un acudiente o a quien dio autorizaciones vigentes → 409 `PERSON_MUST_BE_ADULT`.
- Fuera de alcance: datos de facturación del acudiente, vaciar datos, cambiar el rol, anonimizar (HU-02.07).

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `players`: corregir los datos de una persona.

## Impact

- Módulo People: slice `CorrectPerson`.
- Tabla `people`: sin migración ni cambios de RLS.
- Docs: `conventions.md` 6.2.
- Contrato: `apps/api/openapi/v1.json` gana una operación.
