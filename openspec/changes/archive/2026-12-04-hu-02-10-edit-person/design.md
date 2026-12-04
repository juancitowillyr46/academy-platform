## Context

- **Leído en el código:** `people_update` deja modificar a OWNER, ADMIN y STAFF; HU-02.01 lo usa con STAFF para completar la fecha de nacimiento de un adulto que se inscribe como jugador. Los datos personales llevan `[AuditIgnore]`: el historial guarda el nombre del campo con `[REDACTED]`. El documento es único por academia entre los no borrados.
- **Sin comprobar:** la ruta nueva.

## Goals / Non-Goals

**Goals:** corregir datos sin duplicar documentos ni romper las reglas de edad de acudientes y autorizaciones.

**Non-Goals:** facturación, vaciar datos, cambiar la base o sus permisos.

## Contrato

- `PATCH /api/v1/tenants/{tenantId}/people/{personId}` (Bearer; OWNER, ADMIN) → 200.
- Petición: `{ firstName, lastName, documentType, documentNumber, birthDate, phone, email }`. Todos opcionales, al menos uno. `null` es lo mismo que no enviarlo; un texto vacío es inválido. Tipo y número de documento se pueden enviar juntos o por separado; la unicidad se revisa con el resultado.
- Respuesta: `{ id, firstName, lastName, documentType, documentNumber, birthDate, phone, email }`.
- 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `DOCUMENT_ALREADY_EXISTS` · 409 `PERSON_MUST_BE_ADULT`.

## Decisions

- **Formatos:** los de HU-02.01 (nombres hasta 100 sin caracteres de control; documento de 3 a 20 letras o números; celular `+` y 8 a 15 dígitos; correo válido; fecha entre 1900 y hoy en la zona de la academia). Se escriben en el validador del slice, como en HU-02.03.
- **Orden de reglas:** la persona existe y es jugador o acudiente (404) → si cambia la fecha y la vuelve menor: no es acudiente de nadie ni dio autorizaciones vigentes (409) → guardar.
- **Documento repetido:** no se lee antes; el índice único responde `23505` y se traduce a 409. Así cubre también dos correcciones a la vez.
- **A la vez:** EF escribe solo las columnas cambiadas, sin transacción especial. Gana la última, campo por campo.
- **Ruta en `/people`:** una sola para jugadores y acudientes; el tag de OpenAPI es `People`.
- **Errores nuevos:** `PERSON_MUST_BE_ADULT` en el catálogo de 6.2.

## Archivos

- `Modules/People/Features/CorrectPerson/*` (cinco archivos) y `PeopleModule.cs`.
- Pruebas: `People/CorrectPersonTests.cs` (Int) y `People/CorrectPersonValidatorTests.cs` (Unit).

## Migration Plan

Ninguna migración. Para volver atrás se revierte el código.

## Risks / Trade-offs

- [La base deja a STAFF modificar personas] → solo la API se conecta como `app_api` y la API lo limita a OWNER y ADMIN; decidido por el Product Owner.
- [Volver menor a alguien mientras otra petición lo vincula como acudiente o registra su autorización] → caso muy raro y sin protección: las dos peticiones podrían salir bien. Protegerlo exige transacciones `Serializable` en HU-02.01, HU-02.03 y HU-02.04.
- [Pasar a adulto deja autorizaciones dadas por sus acudientes] → igual que cuando un jugador cumple 18 años; queda como hoy.
