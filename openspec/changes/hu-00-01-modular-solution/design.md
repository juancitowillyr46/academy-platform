## Context

No existe código. Esta historia crea el esqueleto de `apps/api` según la sección 3.4 de `docs/architecture.md` y las reglas de 3.2 y 6.1. No hay endpoints de tenant, tablas ni migración: no aplica escenario de aislamiento.

## Goals / Non-Goals

**Goals:** solución que compila limpia, reglas de dependencia verificadas por test, CI, y un esqueleto en el que las historias siguientes puedan trabajar en paralelo sin chocar.
**Non-Goals:** DbContext, interceptores, autenticación, OpenAPI real, Dockerfile, Hangfire, `mobile.yml`/`web.yml`/`e2e.yml`/`security.yml` (otras historias de EP-00).

## Decisions

### D1. Proyectos y nombres

Ruta física `apps/api/src/...`. Nombre de ensamblado = nombre del proyecto. Un solo TFM `net10.0`.

| Proyecto | Carpeta | Contenido en esta historia |
|---|---|---|
| `AcademyPlatform.Api` | `src/Hosts/AcademyPlatform.Api` | `Program.cs` mínimo (web SDK) |
| `AcademyPlatform.Worker` | `src/Hosts/AcademyPlatform.Worker` | `Program.cs` mínimo (worker SDK), proyecto aparte desde ya (ver pregunta 4) |
| `AcademyPlatform.Shared.Kernel` | `src/Shared/...` | vacío con marcador de ensamblado |
| `AcademyPlatform.Shared.Contracts` | `src/Shared/...` | vacío |
| `AcademyPlatform.Shared.Infrastructure` | `src/Shared/...` | vacío |
| `AcademyPlatform.Providers.Supabase` | `src/Providers/...` | vacío |
| `AcademyPlatform.Modules.<M>.Contracts` | `src/Modules/<M>/<M>.Contracts` | vacío |
| `AcademyPlatform.Modules.<M>` | `src/Modules/<M>/<M>` | solo `<M>Module.cs` (D3) |
| `AcademyPlatform.UnitTests` | `tests/...` | un test mínimo |
| `AcademyPlatform.Architecture.Tests` | `tests/...` | reglas de D4 |
| `AcademyPlatform.Integration.Tests` | `tests/...` | vacío (Testcontainers llega en HU-00.02/00.03) |
| `AcademyPlatform.E2E.Tests` | `tests/...` | vacío |

`<M>` = Tenancy, Platform, People, Groups, Billing, Invoicing, Notifications, Audit (los 8 de 3.2). Dentro del módulo `Domain/`, `Features/` e `Infrastructure/` son carpetas, no proyectos (6.1: sin Application/Domain/Infrastructure por módulo). Los proyectos vacíos llevan solo un `.csproj`; no se crean tipos "por si acaso". Los proyectos de prueba vacíos (Integration, E2E) no deben hacer fallar `dotnet test`.

### D2. Referencias permitidas (única fuente de las reglas)

| Proyecto | Puede referenciar |
|---|---|
| `Shared.Kernel` | nadie |
| `Shared.Contracts` | `Shared.Kernel` |
| `Shared.Infrastructure` | `Shared.Kernel`, `Shared.Contracts` |
| `Providers.Supabase` | `Shared.Kernel`, `Shared.Contracts` |
| `Modules.<M>.Contracts` | `Shared.Kernel`, `Shared.Contracts` |
| `Modules.<M>` | su propio `<M>.Contracts`, `Shared.Kernel`, `Shared.Contracts`, `Shared.Infrastructure`, `Modules.<X>.Contracts` de otros módulos |
| Hosts (`Api`, `Worker`) | todos los proyectos de `src/` |
| `UnitTests` | cualquier proyecto de `src/` |
| `Integration.Tests`, `E2E.Tests` | hosts y cualquier proyecto de `src/` |
| `Architecture.Tests` | ninguno (lee los `.csproj`) |

Prohibido de forma explícita: núcleo de otro módulo, `Providers.Supabase` desde un módulo o desde `Shared.*`, y cualquier referencia desde `Shared.Kernel`. Los hosts son los únicos que ven todo (incluidos los núcleos de los módulos y `Providers.Supabase`).

### D3. Cada módulo se registra solo (sin choques en `Program.cs`)

Cada proyecto `Modules.<M>` expone una sola clase pública `<M>Module` (archivo `<M>Module.cs`, espacio de nombres `AcademyPlatform.Modules.<M>`) con:

```csharp
public static IServiceCollection Add<M>(this IServiceCollection services, IConfiguration configuration);
public static IEndpointRouteBuilder Map<M>Endpoints(this IEndpointRouteBuilder app);   // grupo /api/v1/tenants/{tenantId}/...
```

En esta historia ambos métodos están vacíos (devuelven su receptor). `Program.cs` del host ya llama a los ocho `Add<M>` y los ocho `Map<M>Endpoints` desde esta historia; las historias siguientes **no tocan `Program.cs`**: añaden servicios y rutas dentro del archivo de su propio módulo (los slices en `Features/<CasoDeUso>/`). Así, historias de módulos distintos en paralelo no tocan los mismos archivos; solo dos historias del mismo módulo podrían tocar `<M>Module.cs`, y esas ya van en secuencia por dependencias. No se crea interfaz `IModule` ni escaneo por reflexión (no hay razón en 6.1). Cada `Add<M>` registra además los validadores del ensamblado del módulo (6.1), cuando haya.

Para que el host referencie los módulos, la sección de endpoints de tenant (filtros B3, errores) la aplica el host al grupo base; eso llega en historias posteriores.

### D4. Tests de arquitectura

`AcademyPlatform.Architecture.Tests` con xUnit. Las reglas de esta historia son de **referencias entre proyectos**, que son un hecho del grafo de `.csproj`, no de tipos. Por eso la verificación **lee los `.csproj` de `apps/api/src/**` (XML, `ProjectReference`)**, sin librería de terceros, y compara con la tabla D2. Razón: NetArchTest/ArchUnitNET inspeccionan dependencias entre tipos usados (una referencia de proyecto sin uso real pasaría inadvertida) y suman un paquete sin necesidad. El mensaje de fallo cumple el criterio: `"<ProyectoOrigen> no puede referenciar <ProyectoDestino>: <regla violada>"`.

Un helper privado dentro del proyecto de pruebas carga el grafo y localiza la raíz del repositorio subiendo desde el directorio base. Pruebas (una por regla): módulo→núcleo de otro módulo; módulo o `Shared.*`→`Providers.Supabase`; `Shared.Kernel` sin referencias; allowlist completa de D2 (cubre "solo los hosts referencian todo"); y una prueba que verifica que el verificador detecta una violación sobre un grafo sintético (para probar que el test falla cuando debe). Tests por tipos (p. ej. `Features` sin dependencia de otro módulo, enums con `check`) quedan para historias posteriores con **NetArchTest.Rules**, que se añadirá a `Directory.Packages.props` cuando se use (pregunta 2).

### D5. Configuración de compilación

- `global.json`: SDK `10.0.xxx` instalado (local: 10.0.202), `rollForward: latestFeature`, `allowPrerelease: false` (pregunta 1).
- `Directory.Build.props`: `TargetFramework net10.0`, `Nullable enable`, `ImplicitUsings enable`, `LangVersion latest`, `TreatWarningsAsErrors true`, `EnforceCodeStyleInBuild true`, `AnalysisLevel latest`, `AnalysisMode Recommended`, `GenerateDocumentationFile false`, `Deterministic true`, `ContinuousIntegrationBuild` cuando `CI=true`.
- `Directory.Packages.props`: `ManagePackageVersionsCentrally true`; en esta historia solo paquetes de prueba (`Microsoft.NET.Test.Sdk`, `xunit`, `xunit.runner.visualstudio`, `coverlet.collector` opcional). Sin versiones en los `.csproj`.
- `.editorconfig` en la raíz: UTF-8, LF, 4 espacios en C#, 2 en JSON/YAML/csproj; reglas de estilo (`file-scoped namespaces`, `var` solo si es evidente, `using` fuera, sin `this.`) como `warning` o `error` para que `EnforceCodeStyleInBuild` falle (criterio 5); `.gitattributes` con `* text=auto eol=lf`.
- `apps/api/CLAUDE.md` corto: módulos, barreras, enums y errores, apuntando a `docs/`.
- `README.md` raíz: qué es, requisitos (SDK .NET 10), comandos `dotnet build`/`dotnet test`/`dotnet format`.

### D6. Contenido previsto de `.github/workflows/api.yml`

- Disparadores: `pull_request` con `paths: [apps/api/**, database/**, .github/workflows/api.yml]` y `push` a `main` con los mismos paths (cada workflow corre solo si cambian sus carpetas, 3.4).
- `concurrency` por rama con `cancel-in-progress: true`; `permissions: contents: read`.
- Un job `build-test` en `ubuntu-latest`: `actions/checkout`, `actions/setup-dotnet` con `global-json-file: global.json` (el `global.json` se ubica en la raíz del repositorio para que lo vea la herramienta; ver pregunta 1), caché de NuGet con `cache: true` y `cache-dependency-path` de `Directory.Packages.props`.
- Pasos: `dotnet restore apps/api/AcademyPlatform.slnx --locked-mode` solo si se activa lockfile (no en esta historia) → `dotnet build ... --no-restore -c Release` (falla por analizadores y estilo, criterio 5) → `dotnet format apps/api/AcademyPlatform.slnx --verify-no-changes --no-restore` → `dotnet test ... --no-build -c Release --filter "Category!=E2E"` (los E2E los corre `e2e.yml`).
- Sin secretos. Pasos de Testcontainers y verificación del OpenAPI se añaden en HU-00.02 y siguientes.
- Se ajustará la protección de rama de `main` (exigir el check) fuera del repositorio: tarea manual del Product Owner (pregunta 6).

## Risks / Trade-offs

- El archivo `global.json` fijado a un SDK exacto rompe a quien tenga otro: se mitiga con `rollForward: latestFeature`.
- `AnalysisMode Recommended` + `TreatWarningsAsErrors` puede ser ruidoso al añadir paquetes; se afina con `.editorconfig` caso por caso, sin desactivar el modo global.
- Proyectos vacíos aparentan "estructura sin uso"; es lo que pide el criterio 3 y mantiene el grafo estable para las historias paralelas.
- `Worker` separado desde ya añade un proyecto sin lógica; aun así evita mover referencias después.

## Open Questions

Ver el informe: 1 SDK/global.json, 2 librería de arquitectura, 3 nombres de proyectos de módulo, 4 Worker, 5 reglas de estilo, 6 protección de rama.
