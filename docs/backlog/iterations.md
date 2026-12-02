# Iteraciones

Registro de iteraciones por objetivo (ADR 0027): cada iteración tiene un objetivo y un conjunto de historias, y termina cuando todas están fusionadas. Cómo se trabaja: [7.1](README.md#71-cómo-se-trabaja-el-backlog).

## Iteración 1 · desde 2026-12-01

**Objetivo:** la solución .NET compila con su estructura modular y pasan los tests de arquitectura. Es el piloto del flujo con OpenSpec y subagentes.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-00.01](epic-00-api-foundations/hu-00-01-modular-solution.md) Repositorio y solución con estructura modular | M | 2–3 | 1 (propuesta y desarrollo en una sesión de subagente, ≈6 min) | No | Hecha |

**Revisión:** solución con 36 proyectos, `Program.cs` cerrado (cada módulo se registra solo), 20 tests de arquitectura en verde, build sin advertencias, `dotnet format` y CI (`api.yml`).
**Retrospectiva:** (1) el worktree automático de Claude Code falla en Windows por mayúsculas de la unidad: el orquestador crea los worktrees a mano en `../academy-platform-wt/`; (2) al archivar, OpenSpec deja el `Purpose` de las specs nuevas en TBD: el subagente debe escribirlo y validar con `openspec validate --all --strict`; (3) `openapi/v1.json` queda para HU-00.07; (4) pendiente decidir en 3.4 cuándo se crea `Worker`.

## Próximas (según dependencias)

| Iteración | Historias en paralelo |
|---|---|
| 2 | HU-00.02 (con migración) ∥ HU-00.06 |
| 3 | HU-00.03 ∥ HU-00.07 |
| 4 | HU-00.04 (desde aquí, revisión de aislamiento obligatoria) |
| 5 | HU-00.05 |
| 6 | HU-00.10 · al cerrar EP-00 se reevalúa OpenSpec (ADR 0026) |
