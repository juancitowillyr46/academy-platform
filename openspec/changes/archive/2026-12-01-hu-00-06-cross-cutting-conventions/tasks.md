## 1. Pruebas primero

- [x] 1.1 `[Unit]` UpperSnakeEnumConverter: ida y vuelta `PastDue` ↔ `PAST_DUE`, enum opcional, valor desconocido con error claro
- [x] 1.2 `[Int]` EnumCheckVerifier contra PostgreSQL (Testcontainers): coincide y difiere (tabla de prueba propia)
- [x] 1.3 `[Int]` Errores como Problem Details (400 con `errors`, 404, 405, 500) con `code` y `traceId`, sin stack trace ni SQL
- [x] 1.4 `[Int]` JSON: camelCase, enum `"PAST_DUE"`, fecha ISO 8601, id como texto
- [x] 1.5 `[Unit]` Sección de configuración obligatoria faltante: el arranque falla nombrando la sección
- [x] 1.6 `[Unit]` PagedResult: límite de `pageSize` a 100 y `totalPages`

## 2. Implementación

- [x] 2.1 `Error`, `Result`, `Result<T>`, `PagedResult<T>` en Shared.Kernel
- [x] 2.2 `UpperSnakeEnumConverter<T>` y `ApplyUpperSnakeEnums` en Shared.Infrastructure
- [x] 2.3 `ToProblem`, helpers de resultado y filtro `WithValidation<T>`
- [x] 2.4 Opciones JSON y conversor JSON de enums
- [x] 2.5 Manejo global de errores y extensión `AddApiConventions` / `UseApiConventions` (una línea en Program.cs)
- [x] 2.6 `AddValidatedOptions<T>` con `ValidateOnStart`

## 3. Cierre

- [x] 3.1 Aplicar impactos en `docs/` (la historia no declara ninguno)
- [x] 3.2 Marcar la historia como Hecha lo hace el orquestador
- [x] 3.3 `openspec validate --strict` (v1.json aún no existe: no se regenera)
