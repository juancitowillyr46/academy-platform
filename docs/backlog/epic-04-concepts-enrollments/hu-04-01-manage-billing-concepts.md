# HU-04.01 Configurar conceptos de cobro
MVP · S · Depende de: EP-01

Épica: [EP-04](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner o admin, quiero definir los conceptos que cobro, para usarlos en inscripciones y cobros.

**Criterios de aceptación**
1. `[Int]` Dado un concepto con código, nombre, categoría, periodicidad y precio, cuando lo creo, entonces queda activo → 201.
2. `[Int]` Dado un código repetido en la academia, entonces responde 409 `CONCEPT_CODE_TAKEN`.
3. `[Int]` Dado un concepto con cobros, cuando intento borrarlo, entonces responde 409 `CONCEPT_IN_USE`; se puede desactivar.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/billing-concepts` → 201 · `GET` → 200
- `PATCH /api/v1/tenants/{tenantId}/billing-concepts/{conceptId}` → 200 · `DELETE` → 204 (con cobros → 409 `CONCEPT_IN_USE`)
- Petición: `{ code, name, category, billingPeriod, defaultPrice, isActive }`
- Errores: 400 `VALIDATION_ERROR` · 409 `CONCEPT_CODE_TAKEN`

**Notas técnicas:** tabla `billing_concepts`; código en MAYÚSCULAS.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `CONCEPT_CODE_TAKEN`, `CONCEPT_IN_USE`.
