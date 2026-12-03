# HU-01.07 Gestionar datos legales de la academia
MVP · S · Depende de: HU-01.01

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-01-07-manage-legal-profile

**Descripción:** como owner, quiero registrar los datos legales de mi academia, para poder emitir facturas y cumplir la protección de datos.

**Criterios de aceptación**
1. `[Int]` Dado un owner, cuando guarda razón social, tipo y número de identificación, régimen, dirección, municipio (DANE) y correo, entonces quedan guardados → 200. El teléfono es opcional. Guardar otra vez reemplaza esos datos.
2. `[Int]` Dado un dato obligatorio faltante, entonces responde 400 `VALIDATION_ERROR` con el campo.
3. `[Int]` Dado un owner que guarda, entonces la versión y la fecha del contrato de transmisión no cambian; las ve en la respuesta. La base impide que la API las escriba, en un alta o en un cambio. Tampoco cambian la versión de la política de datos ni los datos de facturación.
4. `[Int]` Dado un OWNER o un ADMIN, cuando consulta, entonces ve los datos, sin los de facturación. STAFF y VIEWER reciben 403 `INSUFFICIENT_ROLE`; la base tampoco les muestra la fila.
5. `[Int]` Dado un ADMIN, STAFF o VIEWER, cuando guarda, entonces responde 403 `INSUFFICIENT_ROLE` y la base también lo impide.
6. `[Int]` Dada una academia sin datos legales, cuando se consultan, entonces responde 404 `RESOURCE_NOT_FOUND`.
7. `[Int]` Dado un owner de otra academia, cuando consulta o guarda, entonces responde 404 y nada cambia.
8. `[Unit]` `[Int]` Dado un NIT sin dígito de verificación o con uno incorrecto, una CC con dígito, o un municipio, correo o teléfono mal escrito, entonces responde 400 `VALIDATION_ERROR` con el campo.
9. `[Int]` Dado un guardado, entonces queda en `audit_logs` con su autor. Guardar lo mismo responde 200 y no agrega historial.
10. `[Int]` Dados dos primeros guardados a la vez, entonces ambos responden 200, queda una sola fila y hay dos registros de historial (o uno, si los datos son iguales). Dos cambios a la vez no mezclan sus datos.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/legal-profile` (OWNER, ADMIN) → 200
- `PUT /api/v1/tenants/{tenantId}/legal-profile` (OWNER) → 200
- Petición: `{ legalName, taxIdType, taxId, taxIdDv, taxRegime, address, cityCode, phone, email }`
- Respuesta (ambos): los mismos campos más `dpaAcceptedVersion` y `dpaAcceptedAt` (solo lectura, pueden ser null)
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 404 `RESOURCE_NOT_FOUND`

**Notas técnicas:** tabla `tenant_legal_profiles` (1 a 1). Las credenciales de facturación no van aquí (HU-06.01). En el MVP la aceptación del contrato de transmisión es el contrato firmado: el operador registra a mano, en la base, su versión y fecha (`dpa_accepted_version`, `dpa_accepted_at`) después de que el owner guarde sus datos. Con el autorregistro (HU-01.08) pasa a `agreement_acceptances`. El municipio se revisa solo por formato (5 dígitos); la lista oficial se decide con la facturación. Si dos personas guardan a la vez, vale el último guardado.
**Impacto en arquitectura:** —
**Impacto en documentación:** [5.4](../../data-model.md#54-diccionario-de-datos) (dígito del ejemplo y reglas de `tenant_legal_profiles`), [4.4](../../security.md#44-protección-de-datos-colombia) (quién lee, quién guarda y quién registra el contrato) y [9](../../open-questions.md) (registro del contrato por el operador; lista de municipios).
