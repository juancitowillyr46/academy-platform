Historia: [HU-00.01](../../../docs/backlog/epic-00-api-foundations/hu-00-01-modular-solution.md)

## Why

# HU-00.01 Repositorio y solución con estructura modular

Crear la solución .NET 10 con la estructura de módulos y sus reglas de dependencia, para que el código crezca ordenado desde el primer commit. Hoy el repositorio solo tiene documentación: no existe `apps/api`.

## What Changes

- Crear `apps/api/AcademyPlatform.slnx` con los proyectos de la sección 3.4 (host `Api`, `Shared.*`, `Providers.Supabase`, un par `<Módulo>.Contracts` + `<Módulo>` por cada módulo de 3.2, y los proyectos de prueba).
- Crear `Directory.Build.props` (nullable, `TreatWarningsAsErrors`, `EnforceCodeStyleInBuild`) y `Directory.Packages.props` (versiones centralizadas), `global.json` y `.editorconfig`.
- Crear `apps/api/CLAUDE.md` y `README.md` de la raíz con cómo compilar y probar.
- Crear tests de arquitectura que hagan cumplir las reglas de dependencia entre proyectos.
- Crear el workflow `.github/workflows/api.yml` (build, format y tests en cada PR).
- Verificar que existen los subagentes `.claude/agents/*` (ya existen en `main`; no se modifican).
- Sin endpoints, sin base de datos y sin migración.

## Capabilities

### New Capabilities
- `solution-structure`: la solución compila limpia y contiene los proyectos y archivos de configuración de 3.4.
- `architecture-rules`: reglas de dependencia entre proyectos verificadas por tests de arquitectura.
- `ci-pipeline`: CI de la API (build, estilo y tests en cada PR).

### Modified Capabilities
- Ninguna.

## Impact

- Código nuevo bajo `apps/api/` y `.github/workflows/api.yml`; archivos de raíz `README.md`, `.editorconfig`, `global.json`.
- Docs: **Impacto en arquitectura**: crea la estructura de la sección 3.4 (`docs/architecture.md`). Impacto en documentación: ninguno (se podrá añadir en 3.4 la lista exacta de proyectos si difiere; ver design.md).
- Tablas: ninguna. Migración: ninguna.
