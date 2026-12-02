# HU-00.01 Repositorio y solución con estructura modular
MVP · M · Depende de: —

Épica: [EP-00](README.md) · Estado: ver la tabla de la épica
Spec: openspec/specs/solution-structure, openspec/specs/architecture-rules, openspec/specs/ci-pipeline

**Descripción:** crear la solución .NET 10 con la estructura de módulos y sus reglas de dependencia, para que el código crezca ordenado desde el primer commit.

**Criterios de aceptación**
1. `[V]` Dado el repositorio clonado, cuando ejecuto `dotnet build`, entonces compila sin errores ni advertencias (`TreatWarningsAsErrors`).
2. `[Arq]` Dadas las reglas de dependencia (ningún módulo referencia el núcleo de otro ni `Providers.Supabase`; `Shared.Kernel` no referencia a nadie; solo los hosts referencian todo), cuando un cambio viola una, entonces el test falla indicando la dependencia prohibida.
3. `[M]` Existen los proyectos de la [sección 3.4](../../architecture.md#34-estructura-del-proyecto-monorepo), `Directory.Packages.props`, `Directory.Build.props`, `CLAUDE.md`, `.editorconfig`, `README.md` y la documentación de `docs/`.
4. `[V]` CI (`api.yml`) ejecuta build y pruebas en cada PR.
5. `[V]` Dado un cambio que no respeta `.editorconfig` o los analizadores, cuando corre CI, entonces falla `dotnet build` (`EnforceCodeStyleInBuild`) o `dotnet format --verify-no-changes`.
6. `[M]` Existen `.claude/agents/story-developer.md` y `.claude/agents/tenant-isolation-reviewer.md`, conservados como listas de control; no se lanzan como subagentes (ADR 0028).

**Contrato:** —
**Notas técnicas:** solución `apps/api/AcademyPlatform.slnx`; .NET 10, nullable activado. Reglas de diseño y estilo en [6.1](../../conventions.md#61-código-net).
**Impacto en arquitectura:** crea la estructura de la sección 3.4.
**Impacto en documentación:** —
