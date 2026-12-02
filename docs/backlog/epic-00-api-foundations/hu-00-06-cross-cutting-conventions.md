# HU-00.06 Convenciones transversales de datos y API
MVP · M · Depende de: HU-00.01

Épica: [EP-00](README.md) · Estado: ver la tabla de la épica
Spec: openspec/specs/api-conventions

**Descripción:** aplicar las convenciones de forma automática, para que todas las funcionalidades respondan igual sin repetir código.

**Criterios de aceptación**
1. `[Unit]` Dado `UpperSnakeEnumConverter<T>`, cuando convierte, entonces funciona en ambos sentidos (`PastDue` ↔ `PAST_DUE`), con enums opcionales, y un valor desconocido da un error claro.
2. `[Int]` Dado cada enum, entonces sus valores coinciden con el `check` de su columna.
3. `[Int]` Dado un error (datos inválidos, ruta inexistente, método no permitido, excepción), entonces la respuesta es Problem Details con `code` y `traceId`, sin stack trace ni SQL.
4. `[Int]` Dada una respuesta, entonces el JSON usa camelCase, enums en MAYÚSCULAS, fechas ISO 8601 e ids como texto.
5. `[Unit]` Dada una sección de configuración obligatoria faltante, cuando arranca la API, entonces falla indicando cuál.

**Contrato:** formato común de errores (Problem Details, [6.2](../../conventions.md#62-api-rest)) y de listas paginadas (`items`, `page`, `pageSize`, `totalCount`, `totalPages`; `pageSize` máximo 100).
**Notas técnicas:** un único método `ToProblem` traduce `Result` → Problem Details. Validación con FluentValidation: un filtro de endpoint común ejecuta el validador del slice y responde 400 `VALIDATION_ERROR` con `errors` por campo ([6.1](../../conventions.md#61-código-net)).
**Impacto en arquitectura:** —
**Impacto en documentación:** [6.2](../../conventions.md#62-api-rest): se agrega `METHOD_NOT_ALLOWED` (405) al catálogo inicial de códigos.
