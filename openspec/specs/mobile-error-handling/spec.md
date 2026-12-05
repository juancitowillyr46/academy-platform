# mobile-error-handling Specification

## Purpose

Errores de la API en el móvil: mensaje en español por `code`, errores de validación en los campos del formulario y aviso de 401 para cerrar la sesión (HU-10.04).

## Requirements

### Requirement: A Problem Details becomes a Spanish message by its code
El móvil SHALL mostrar el mensaje en español del catálogo de `packages/domain` según el `code` del Problem Details, y SHALL mostrar un mensaje genérico con el `traceId` cuando el `code` es desconocido.

#### Scenario: [Unit] Mensaje por code
- **WHEN** llega un Problem Details con `code` `DOCUMENT_ALREADY_EXISTS`, y otro con un `code` que no está en el catálogo
- **THEN** el primero da "Ya existe una persona con ese documento." y el segundo el mensaje genérico con su `traceId`

### Requirement: Validation errors go to the form fields
El móvil SHALL asignar cada clave de `errors` de un `VALIDATION_ERROR` al campo del formulario con el mismo nombre.

#### Scenario: [Unit] Errores en los campos
- **WHEN** llega un `VALIDATION_ERROR` con `errors` en `player.firstName`
- **THEN** el formulario marca `player.firstName` con el primer mensaje de esa clave

### Requirement: A 401 calls the sign-out registered by the app
El cliente de la API SHALL llamar al cierre de sesión que registra la app cuando una respuesta es 401.

#### Scenario: [Unit] 401
- **WHEN** una llamada responde 401
- **THEN** se llama una vez al cierre de sesión registrado
