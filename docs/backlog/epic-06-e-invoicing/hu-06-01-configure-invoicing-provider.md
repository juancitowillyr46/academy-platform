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

**Impacto en arquitectura:** primer uso de Vault desde `Providers.Supabase`.
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `LEGAL_PROFILE_INCOMPLETE`.
