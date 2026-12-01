# HU-01.07 Gestionar datos legales de la academia
MVP · S · Depende de: HU-01.01

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner, quiero registrar los datos legales de mi academia, para poder emitir facturas y cumplir la protección de datos.

**Criterios de aceptación**
1. `[Int]` Dado un owner, cuando guarda razón social, tipo y número de identificación, régimen, dirección, municipio (DANE) y correo, entonces quedan guardados → 200.
2. `[Int]` Dado un dato obligatorio faltante, entonces responde 400 `VALIDATION_ERROR` con el campo.
3. `[Int]` Dada la aceptación del contrato de transmisión, entonces se guardan su versión y fecha.

**Contrato**
- `GET · PUT /api/v1/tenants/{tenantId}/legal-profile` → 200
- Petición: `{ legalName, taxIdType, taxId, taxIdDv, taxRegime, address, cityCode, phone, email, dpaAcceptedVersion }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE`

**Notas técnicas:** tabla `tenant_legal_profiles` (1 a 1). Las credenciales de facturación no van aquí (HU-06.01). En el MVP la aceptación del contrato de transmisión es el contrato firmado: el operador registra su versión y fecha (`dpa_accepted_version`, `dpa_accepted_at`). Con el autorregistro (HU-01.08) pasa a `agreement_acceptances`.
**Impacto en arquitectura:** —
**Impacto en documentación:** —
