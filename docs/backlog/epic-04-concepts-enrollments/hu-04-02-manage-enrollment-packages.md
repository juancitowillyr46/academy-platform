# HU-04.02 Crear paquetes de inscripción
MVP · S · Depende de: HU-04.01

Épica: [EP-04](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-04-02-manage-enrollment-packages

**Descripción:** como owner o admin, quiero agrupar conceptos en paquetes con precios promocionales opcionales, para inscribir más rápido.

**Criterios de aceptación**
1. `[Int]` Dado un paquete con ítems (precio opcional; vacío = precio de lista), cuando lo creo, entonces queda activo → 201.
2. `[Unit]` Dado `promoMonths` en un concepto ONCE, entonces responde 400 `VALIDATION_ERROR`.
3. `[Int]` Dada una vigencia vencida, entonces el paquete no aparece como disponible para inscribir.
4. `[Int]` Dado un paquete desactivado, entonces no aparece como disponible para inscribir y sigue en la lista completa.
5. `[Int]` Dada la lista de paquetes, entonces cada paquete trae sus ítems.
6. `[Int]` Dado un paquete con un concepto desactivado, entonces no aparece como disponible para inscribir.
7. `[Int]` Dado un STAFF, entonces puede listar pero no crear, cambiar ni borrar (403 `INSUFFICIENT_ROLE`); un VIEWER no puede listar (403).
8. `[M]` Un owner o admin ve los paquetes (boceto 23d), crea y edita uno con sus conceptos (bocetos 23e y 23f) y lo desactiva o borra desde sus acciones (boceto 23b).
9. `[Int]` Dado un precio con centavos en un ítem, cuando creo o cambio un paquete, entonces responde 400 `VALIDATION_ERROR` y no se guarda nada.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/enrollment-packages` → 201 · `GET ?available=true` → 200 (cada paquete con sus `items`)
- Petición: `{ name, description, validFrom, validTo, isActive, items: [{ conceptId, price, promoMonths, quantity }] }`
- `PATCH .../enrollment-packages/{packageId}` → 200 · `DELETE` → 204 (borrado lógico; las inscripciones ya hechas conservan sus precios)
- Roles: `GET` OWNER, ADMIN y STAFF; el resto OWNER y ADMIN
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 404

**Notas técnicas:** un paquete tiene al menos un concepto, sin repetir; `promoMonths` exige `price`. El precio dentro del paquete va en pesos enteros, de 0 en adelante y sin centavos (la columna sigue siendo `numeric(12,2)`). `PATCH` recibe solo `{ isActive }` o el paquete completo, que reemplaza sus ítems.

**Impacto en arquitectura:** —
**Impacto en documentación:** —
