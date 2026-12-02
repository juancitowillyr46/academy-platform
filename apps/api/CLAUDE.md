# CLAUDE.md (apps/api)

Reglas propias de la API. Las reglas generales están en el `CLAUDE.md` de la raíz; el detalle, en `docs/`.

## Estructura

- Solución: `AcademyPlatform.slnx`. .NET 10, `Nullable` activado, `TreatWarningsAsErrors` y `EnforceCodeStyleInBuild`.
- `src/Hosts/AcademyPlatform.Api`: arranque. `Program.cs` ya llama a `Add<Módulo>` y `Map<Módulo>Endpoints` de cada módulo; **no se edita** al agregar casos de uso.
- `src/Shared/` (`Kernel`, `Contracts`, `Infrastructure`) y `src/Providers/AcademyPlatform.Providers.Supabase`.
- `src/Modules/<M>/AcademyPlatform.Modules.<M>` (núcleo: `Domain/`, `Features/`, `Infrastructure/`) y `AcademyPlatform.Modules.<M>.Contracts`.

## Módulos y dependencias

- Un módulo solo referencia el `*.Contracts` de otro, nunca su núcleo ni `Providers.Supabase`. `Shared.Kernel` no referencia a nadie. Un `*.Contracts` no referencia otro `*.Contracts`. Solo el host ve todo.
- Lo verifica `tests/AcademyPlatform.Architecture.Tests` (lee los `.csproj`). Al crear un proyecto nuevo, actualiza `DependencyRules.cs`.
- Cada caso de uso es un slice en `Features/<CasoDeUso>/` (ver 6.1 de `docs/conventions.md`); sin repositorios sobre EF, sin mediador, sin abstracciones nuevas sin razón en 6.1.

## Barreras, enums y errores

- Tenant solo desde la ruta `/api/v1/tenants/{tenantId}/...`; otro tenant → 404; `TenantId` lo asigna el interceptor.
- Enums PascalCase, guardados como `text` con códigos UPPER_SNAKE. Errores de negocio con `Result`; Problem Details con `code` y `traceId`.

## Comandos

```bash
dotnet build apps/api/AcademyPlatform.slnx
dotnet test  apps/api/AcademyPlatform.slnx
dotnet format apps/api/AcademyPlatform.slnx --verify-no-changes
```
