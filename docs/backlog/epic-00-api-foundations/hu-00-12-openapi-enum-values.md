# HU-00.12 Documentar los valores de las listas cerradas en el OpenAPI
MVP · S · Depende de: HU-00.07

Épica: [EP-00](README.md) · Estado: ver la tabla de la épica

**Objetivo:** que el OpenAPI liste los valores de cada lista cerrada (por ejemplo `MemberRole`: `OWNER`, `ADMIN`, `STAFF`, `VIEWER`), para que el cliente generado del móvil los tipe en lugar de `unknown`.

**Por refinar:** criterios y contrato se completan al evaluarla.
- Hoy `MemberRole` sale como `{}` en `apps/api/openapi/v1.json`; lo encontró la evaluación de HU-10.05 (2026-12-05).
- Por decidir: si se corrigen todas las listas cerradas a la vez (`UpperSnakeEnumConverter<T>`).

**Impacto en arquitectura:** —
**Impacto en documentación:** por definir.
