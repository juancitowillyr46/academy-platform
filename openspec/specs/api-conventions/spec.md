# api-conventions Specification

## Purpose

Convenciones transversales de datos y API aplicadas de forma automática: enums UPPER_SNAKE, errores Problem Details, JSON, listas paginadas y validación de configuración al arrancar.

## Requirements

### Requirement: Enums are stored as UPPER_SNAKE text
`UpperSnakeEnumConverter<T>` SHALL convertir en ambos sentidos entre el valor PascalCase del enum y su código `UPPER_SNAKE` (`PastDue` ↔ `PAST_DUE`), soportar enums opcionales (`T?`) y fallar con un error claro ante un valor desconocido. Nunca se guarda el número.

#### Scenario: [Unit] El conversor funciona en ambos sentidos
- **WHEN** se convierte `PastDue` al proveedor y `PAST_DUE` al modelo, con un enum obligatorio y uno opcional (`null` ↔ `null`)
- **THEN** el resultado es `PAST_DUE` y `PastDue` respectivamente, y un valor desconocido lanza un error que nombra el enum y el valor

### Requirement: Every enum matches the check of its column
El sistema SHALL contar con una prueba que compara los valores de cada enum con el `check` de su columna en la base.

#### Scenario: [Int] Los valores del enum coinciden con el check
- **WHEN** se ejecuta la verificación para un enum registrado con su tabla y columna
- **THEN** los códigos `UPPER_SNAKE` del enum son exactamente los del `check`, y la prueba falla indicando enum, columna y diferencias si no coinciden

### Requirement: Errors are Problem Details
Todo error (datos inválidos, ruta inexistente, método no permitido, excepción no controlada) SHALL responder `application/problem+json` (RFC 9457) con `type`, `title`, `status`, `detail`, `code` (UPPER_SNAKE) y `traceId`, sin stack trace, SQL ni nombres internos. Un único `ToProblem` SHALL traducir `Result` a Problem Details.

#### Scenario: [Int] Los errores responden Problem Details
- **WHEN** una petición envía datos inválidos, pide una ruta inexistente, usa un método no permitido o provoca una excepción
- **THEN** responde 400 `VALIDATION_ERROR` (con `errors` por campo), 404 `RESOURCE_NOT_FOUND`, 405 y 500 `INTERNAL_ERROR` respectivamente, todos con `code` y `traceId`, y el cuerpo no contiene stack trace ni SQL

### Requirement: JSON follows the API conventions
El JSON de la API SHALL usar propiedades camelCase, enums en MAYÚSCULAS (`UPPER_SNAKE`), fechas ISO 8601 e ids (uuid) como texto.

#### Scenario: [Int] El JSON respeta las convenciones
- **WHEN** un endpoint devuelve un objeto con propiedades compuestas, un enum, una fecha y un id
- **THEN** el JSON tiene camelCase, el enum como `"PAST_DUE"`, la fecha en ISO 8601 y el id como cadena

### Requirement: Required configuration fails fast
Cada sección de configuración obligatoria SHALL validarse al arrancar (`ValidateOnStart`); si falta o es inválida, la API SHALL fallar indicando cuál.

#### Scenario: [Unit] Falta una sección obligatoria
- **WHEN** arranca la API sin una sección obligatoria
- **THEN** el arranque falla con un error que nombra la sección y la propiedad faltante

### Requirement: Paged list format
Las listas SHALL responder `{ items, page, pageSize, totalCount, totalPages }` con `pageSize` máximo 100.

#### Scenario: [Unit] El modelo de lista calcula la paginación
- **WHEN** se crea una lista paginada con `totalCount`, `page` y un `pageSize` mayor que 100
- **THEN** `pageSize` se limita a 100 y `totalPages` es el techo de `totalCount / pageSize`
