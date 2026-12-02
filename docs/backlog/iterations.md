# Iteraciones

Registro de iteraciones por objetivo (ADR 0027): cada iteración tiene un objetivo y un conjunto de historias, y termina cuando todas están fusionadas. Cómo se trabaja: [7.1](README.md#71-cómo-se-trabaja-el-backlog).

## Iteración 1 · desde 2026-12-01

**Objetivo:** la solución .NET compila con su estructura modular y pasan los tests de arquitectura. Es el piloto del flujo con OpenSpec y subagentes.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-00.01](epic-00-api-foundations/hu-00-01-modular-solution.md) Repositorio y solución con estructura modular | M | 2–3 | | No | Pendiente |

**Revisión:** —
**Retrospectiva:** —

## Próximas (según dependencias)

| Iteración | Historias en paralelo |
|---|---|
| 2 | HU-00.02 (con migración) ∥ HU-00.06 |
| 3 | HU-00.03 ∥ HU-00.07 |
| 4 | HU-00.04 (desde aquí, revisión de aislamiento obligatoria) |
| 5 | HU-00.05 |
| 6 | HU-00.10 · al cerrar EP-00 se reevalúa OpenSpec (ADR 0026) |
