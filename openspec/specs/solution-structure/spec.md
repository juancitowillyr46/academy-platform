# solution-structure Specification

## Purpose

Estructura de la solución `apps/api/AcademyPlatform.slnx`: proyectos, archivos de configuración compartidos y archivos obligatorios del repositorio (incluidos los subagentes de `.claude/agents/`).

## Requirements

### Requirement: Solution builds clean
La solución `apps/api/AcademyPlatform.slnx` SHALL compilar con `dotnet build` sin errores ni advertencias, con `TreatWarningsAsErrors` activado.

#### Scenario: [V] Compilación limpia desde el repositorio clonado
- **WHEN** ejecuto `dotnet build apps/api/AcademyPlatform.slnx` en un clon limpio
- **THEN** la compilación termina con 0 errores y 0 advertencias

### Requirement: Repository skeleton exists
El repositorio SHALL contener los proyectos de la sección 3.4 de `docs/architecture.md` (salvo `AcademyPlatform.Worker`, que se crea cuando Hangfire salga de la API), `Directory.Packages.props`, `Directory.Build.props`, `CLAUDE.md`, `.editorconfig`, `README.md` y la documentación de `docs/`.

#### Scenario: [M] Existen los proyectos y archivos de configuración
- **WHEN** reviso el árbol de `apps/api` y la raíz del repositorio
- **THEN** existen los proyectos de host `Api`, `Shared.*`, `Providers.Supabase`, cada módulo con su `*.Contracts` y los cuatro proyectos de prueba
- **AND** existen `Directory.Build.props`, `Directory.Packages.props`, `.editorconfig`, `README.md`, `CLAUDE.md` y `docs/`

### Requirement: Claude Code subagents exist
El repositorio SHALL contener los subagentes `.claude/agents/story-developer.md` y `.claude/agents/tenant-isolation-reviewer.md` (ADR 0027).

#### Scenario: [M] Existen los subagentes
- **WHEN** reviso `.claude/agents/`
- **THEN** existen `story-developer.md` y `tenant-isolation-reviewer.md`
