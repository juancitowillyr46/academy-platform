# HU-04.02 Crear paquetes de inscripción
MVP · S · Depende de: HU-04.01

Épica: [EP-04](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner o admin, quiero agrupar conceptos en paquetes con precios promocionales opcionales, para inscribir más rápido.

**Criterios de aceptación**
1. `[Int]` Dado un paquete con ítems (precio opcional; vacío = precio de lista), cuando lo creo, entonces queda activo → 201.
2. `[Unit]` Dado `promoMonths` en un concepto ONCE, entonces responde 400 `VALIDATION_ERROR`.
3. `[Int]` Dada una vigencia vencida, entonces el paquete no aparece como disponible para inscribir.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/enrollment-packages` → 201 · `GET ?available=true` → 200
- Petición: `{ name, description, validFrom, validTo, items: [{ conceptId, price, promoMonths, quantity }] }`
- `PATCH .../enrollment-packages/{packageId}` → 200 · `DELETE` → 204 (borrado lógico; las inscripciones ya hechas conservan sus precios)
- Errores: 400 `VALIDATION_ERROR`

**Impacto en arquitectura:** —
**Impacto en documentación:** —
