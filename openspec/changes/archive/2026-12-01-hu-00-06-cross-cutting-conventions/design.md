## Context

Base: solución modular de HU-00.01. Esta historia no toca tablas, migraciones ni endpoints de tenant. Convenciones: `docs/conventions.md` 6.1 y 6.2. HU-00.02 trabaja en paralelo en `Shared.Infrastructure` y el host; por eso la configuración del host va en archivos de extensión propios y `Program.cs` recibe una sola línea nueva (`builder.AddApiConventions()`) más `app.UseApiConventions()`.

## Goals / Non-Goals

**Goals:** comportamiento común y automático de errores, JSON, validación, enums y configuración.
**Non-Goals:** `AppDbContext`, migraciones, autenticación, OpenAPI (`v1.json` llega con HU-00.07), endpoints de negocio.

## Decisions

Ubicación (sin abstracciones nuevas fuera de 6.1):

| Pieza | Proyecto | Archivo |
|---|---|---|
| `Error`, `Result`, `Result<T>`, `PagedResult<T>` | `Shared.Kernel` | `Results/*.cs`, `Paging/PagedResult.cs` |
| `UpperSnakeEnumConverter<T>`, `ApplyUpperSnakeEnums` | `Shared.Infrastructure` | `Persistence/UpperSnakeEnumConverter.cs` |
| `ToProblem`, `ToCreated`, `WithValidation<T>` | `Shared.Infrastructure` | `Http/ResultExtensions.cs`, `Http/ValidationFilter.cs` |
| Opciones JSON | `Shared.Infrastructure` | `Http/JsonConfiguration.cs` (`UpperSnakeEnumJsonConverterFactory`) |
| Manejo global de errores, extensión de arranque | `Shared.Infrastructure` | `Http/GlobalExceptionHandler.cs`, `Http/ApiConventionsExtensions.cs` |
| `AddValidatedOptions<T>` | `Shared.Infrastructure` | `Configuration/ValidatedOptionsExtensions.cs` |

Implementación: todo vive en `Shared.Infrastructure` (archivos nuevos, sin tocar los de HU-00.02); el host solo recibe `AddApiConventions()` y `UseApiConventions()` en `Program.cs`.

**UpperSnakeEnumConverter<T>.** `ValueConverter<T,string>` para `T : struct, Enum`. Al construirse (campo estático por `T`) precalcula dos diccionarios `T→string` y `string→T` recorriendo `Enum.GetValues<T>()`; `PastDue` → `PAST_DUE` por inserción de `_` en cada transición minúscula→mayúscula y paso a mayúsculas. Valor desconocido: `InvalidOperationException` con enum y valor ("El valor 'X' no es válido para el enum Y"). Opcionales: EF aplica el conversor sobre `T?` con `null ↔ null`. `ApplyUpperSnakeEnums(this ModelBuilder)` recorre `modelBuilder.Model.GetEntityTypes()` → propiedades cuyo tipo (o su subyacente de `Nullable`) es enum, y asigna el conversor con `HasConversion` en bucle; así ningún enum se configura a mano ni se guarda el número. El método se invoca desde `OnModelCreating` (lo agrega HU-00.02 o su fusión; aquí solo existe la extensión y se prueba con un `DbContext` mínimo de prueba).
El mismo algoritmo de nombres lo comparte el serializador JSON (`UpperSnakeEnumJsonConverterFactory`) para que base y API usen un único código.

**Result / Error / ToProblem.** `record Error(string Code, string Title, string Detail, int Status)`; `Result` y `Result<T>` con `IsSuccess`, `Value`, `Error` y conversión implícita desde `Error` y desde `T` (como en el ejemplo de 6.1). `ToProblem(this Error)` es el **único** punto que arma `Results.Problem(...)` con `application/problem+json`, `status`, `title`, `detail`, `type` (`https://academy-platform/errors/{code-kebab}`), extensiones `code` y `traceId` (de `Activity.Current?.TraceId` o `HttpContext.TraceIdentifier`). Helpers `ToOk` / `ToCreated(location)` / `ToNoContent` llaman a `ToProblem` en el caso de error.

**Manejo global de errores.** `AddProblemDetails` con `CustomizeProblemDetails` que agrega `code` (por defecto según estado: 400 `VALIDATION_ERROR`, 401 `UNAUTHENTICATED`, 404 `RESOURCE_NOT_FOUND`, 405 `METHOD_NOT_ALLOWED`, 500 `INTERNAL_ERROR`) y `traceId`; `UseExceptionHandler` (`IExceptionHandler` que registra la excepción con su `traceId` y responde 500 `INTERNAL_ERROR` con detalle genérico en español); `UseStatusCodePages` para 404/405 sin cuerpo. Nunca se serializa `Exception`, SQL ni nombres internos, tampoco en Development. Un JSON mal formado responde 400 `VALIDATION_ERROR`. `METHOD_NOT_ALLOWED` no está en el catálogo inicial de 6.2: ver duda 2.

**Filtro de validación.** `WithValidation<TRequest>(this RouteHandlerBuilder)` agrega un `IEndpointFilter` que obtiene el argumento `TRequest`, resuelve `IValidator<TRequest>` y, si hay fallos, responde 400 `VALIDATION_ERROR` con `errors: { campoCamelCase: [mensajes] }`. Validadores registrados por escaneo del ensamblado de cada módulo (`AddValidatorsFromAssembly`); mensajes en español (`ValidatorOptions.Global.LanguageManager.Culture = es`). Sin tenantId en peticiones.

**Opciones JSON.** `ConfigureHttpJsonOptions`: `PropertyNamingPolicy = CamelCase`, `UpperSnakeEnumJsonConverterFactory` (lectura y escritura `"PAST_DUE"`), `Guid` como texto (por defecto), `DateOnly` `yyyy-MM-dd`, `DateTimeOffset`/`DateTime` ISO 8601 en UTC, `null` explícito (no se omite). Los diccionarios de errores usan la misma política camelCase.

**PagedResult<T>.** `record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount, int TotalPages)` con `Create(items, page, pageSize, totalCount)` que limita `pageSize` a 100 (constante `MaxPageSize`), mínimo `page = 1` y `TotalPages = ceil(totalCount / pageSize)`. Sin consulta EF (extensión `ToPagedAsync` la agrega la primera historia que liste).

**Configuración al arrancar.** Patrón Options de 6.1: método genérico `AddValidatedOptions<TOptions>(section)` = `AddOptions<T>().BindConfiguration(section).ValidateDataAnnotations().ValidateOnStart()`. Un fallo lanza `OptionsValidationException` cuyo mensaje nombra la sección y la propiedad (`DataAnnotation validation failed for 'Database' ... 'ConnectionString'`). Se justifica en 6.1 (fila Options). Esta historia entrega el método y una `OptionsExample` solo de prueba; cada HU declara sus propias opciones.

**Criterio 2 (enum vs check).** Mecanismo: `EnumCheckVerifier` (en `Integration.Tests`, helper de prueba) recibe una conexión Npgsql y un registro `(tipo enum, tabla, columna)`, lee el `check` con `pg_get_constraintdef` de `pg_constraint`, extrae los literales y los compara con los códigos `UPPER_SNAKE` del enum. En esta rama se prueba el mecanismo con un PostgreSQL de Testcontainers y una tabla de prueba creada en la propia prueba (caso coincide y caso difiere), sin depender de HU-00.02. El registro real queda vacío; cada historia que cree una tabla con enum lo agrega, y al fusionarse HU-00.02 la misma verificación corre contra `database/` migrado. Ver duda 1.

## Risks / Trade-offs

- Conflicto con HU-00.02 en `Program.cs` y `Shared.Infrastructure.csproj`: se limita a una línea y a referencias de paquete nuevas.
- Paquetes nuevos (FluentValidation, Npgsql/Testcontainers en pruebas) entran por `Directory.Packages.props`.
- `ApplyUpperSnakeEnums` no puede probarse contra tablas reales hasta HU-00.02: se prueba con un modelo mínimo.
