# HU-06.01 Configurar el proveedor de facturación
MVP · S · Depende de: HU-01.07

Épica: [EP-06](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner, quiero configurar mi proveedor de facturación, para que los pagos se facturen solos.

**Criterios de aceptación**
1. `[Int]` Dado un proveedor y sus credenciales, cuando guardo, entonces las credenciales van a Vault y en la base queda solo la referencia → 200.
2. `[Int]` Dados datos legales incompletos (HU-01.07), entonces responde 409 `LEGAL_PROFILE_INCOMPLETE`.
3. `[Int]` Dada una consulta de la configuración, entonces nunca devuelve las credenciales.

**Contrato**
- `PUT /api/v1/tenants/{tenantId}/invoicing-settings` → 200 · `GET` → 200 `{ provider, isConfigured }`
- Petición: `{ provider, credentials: { ... } }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 409 `LEGAL_PROFILE_INCOMPLETE`

**Notas técnicas:** desde HU-02.13, `people.document_type` acepta también PPT, PEP y FOREIGN_ID; el documento de facturación (`guardians.invoice_document_type`: CC, NIT, CE) no cambió. Aquí se revisa con los tipos que acepta la DIAN y cómo se factura a un acudiente con PPT, PEP o documento extranjero.

**Impacto en arquitectura:** primer uso de Vault desde `Providers.Supabase`.
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `LEGAL_PROFILE_INCOMPLETE`.
