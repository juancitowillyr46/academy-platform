# HU-04.01 Configurar conceptos de cobro
MVP · S · Depende de: EP-01

Épica: [EP-04](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-04-01-manage-billing-concepts

**Descripción:** como owner o admin, quiero definir los conceptos que cobro, para usarlos en inscripciones y cobros.

**Criterios de aceptación**
1. `[Int]` Dado un concepto con nombre, categoría, periodicidad y precio, cuando lo creo, entonces queda activo, con un código que la API genera a partir del nombre → 201.
2. `[Int]` Dado un nombre cuyo código ya existe en la academia, cuando creo el concepto, entonces la API genera otro código distinto → 201.
3. `[Int]` Dado un concepto incluido en un paquete no borrado, cuando intento borrarlo, entonces responde 409 `CONCEPT_IN_USE`; se puede desactivar.
4. `[Int]` Dado un concepto incluido en un paquete no borrado, cuando cambio su periodicidad, entonces responde 409 `CONCEPT_IN_USE`.
5. `[Int]` Dado un concepto sin uso, cuando lo borro, entonces responde 204 y deja de aparecer en la lista.
6. `[Int]` Dado un STAFF, entonces puede listar pero no crear, cambiar ni borrar (403 `INSUFFICIENT_ROLE`); un VIEWER no puede listar (403).
7. `[M]` Un owner o admin llega desde "Academia" a "Conceptos y paquetes" (boceto 23), crea y edita un concepto (boceto 23c) y lo desactiva o borra desde sus acciones (boceto 23b). Staff y viewer no ven esa opción.
8. `[Int]` Dado un precio con centavos, cuando creo o cambio un concepto, entonces responde 400 `VALIDATION_ERROR` y no se guarda nada.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/billing-concepts` → 201 · `GET` → 200
- `PATCH /api/v1/tenants/{tenantId}/billing-concepts/{conceptId}` → 200 · `DELETE` → 204 (en un paquete → 409 `CONCEPT_IN_USE`)
- Petición: `{ name, category, billingPeriod, defaultPrice, isActive }`
- Roles: `GET` OWNER, ADMIN y STAFF; el resto OWNER y ADMIN
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 404 · 409 `CONCEPT_IN_USE`

**Notas técnicas:** tabla `billing_concepts`; el código no se pide ni se cambia: lo genera la API en MAYÚSCULAS y la respuesta lo incluye. Nombre obligatorio, hasta 100 caracteres. El precio va en pesos enteros, de 0 en adelante y sin centavos (la columna sigue siendo `numeric(12,2)`). El código sale del nombre («Mensualidad Sub-10» → `MENSUALIDAD_SUB_10`) y no cambia al renombrar. El rechazo por cobros lo agrega la historia que cree `charges`.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `CONCEPT_IN_USE`.
