# HU-00.09 Suite de aislamiento completa
MVP · M · Depende de: EP-06

Épica: [EP-00](README.md) · Estado: ver la tabla de la épica

**Descripción:** confirmar que ningún módulo deja ver ni modificar datos de otra academia, antes del piloto.

**Criterios de aceptación**
1. `[Int]` Dadas dos academias con datos en todos los módulos, cuando un miembro de A intenta leer, crear, modificar o anular datos de B en cada endpoint, entonces recibe 404 y nada cambia.
2. `[M]` Cada endpoint del OpenAPI con `tenantId` tiene al menos un caso en la suite.

**Notas de HU-00.10 (por decidir al refinar):**
- Prueba que falle si una función de `public` puede ser ejecutada por `anon` o `authenticated`.
- Evaluar si `app_api` necesita seguir siendo miembro de `authenticated` (lo exige HU-00.02): las políticas ya son `to app_api`. Comprobar también a qué otros roles y esquemas (`storage`) daría acceso.
- La E2E de la clave pública acepta un rechazo (401 o 403) o una lista vacía; puede exigir solo el rechazo.

**Contrato:** —
**Impacto en arquitectura:** —
**Impacto en documentación:** —
