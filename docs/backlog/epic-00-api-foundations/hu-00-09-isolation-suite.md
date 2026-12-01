# HU-00.09 Suite de aislamiento completa
MVP · M · Depende de: EP-06

Épica: [EP-00](README.md) · Estado: ver la tabla de la épica

**Descripción:** confirmar que ningún módulo deja ver ni modificar datos de otra academia, antes del piloto.

**Criterios de aceptación**
1. `[Int]` Dadas dos academias con datos en todos los módulos, cuando un miembro de A intenta leer, crear, modificar o anular datos de B en cada endpoint, entonces recibe 404 y nada cambia.
2. `[M]` Cada endpoint del OpenAPI con `tenantId` tiene al menos un caso en la suite.

**Contrato:** —
**Impacto en arquitectura:** —
**Impacto en documentación:** —
