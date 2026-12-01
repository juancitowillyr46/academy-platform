# EP-04 — Conceptos e inscripciones

**Estado:** Pendiente · **Prioridad:** MVP · **Esfuerzo:** 3 S + 3 M

**Descripción**
Que la academia defina lo que cobra e inscriba jugadores generando sus cobros.
- **Incluye:** conceptos, paquetes, inscripción, cobro suelto, anulación, mensualidades automáticas.
- **No incluye:** pausar o finalizar inscripciones, descuentos por hermanos o becas (Post-MVP).

**Criterios de aceptación**
- Juan se inscribe con "Promo enero 2027" y quedan su inscripción, su matrícula y su uniforme como cobros.
- Las mensualidades se generan solas cada periodo, con el precio promocional y luego el regular, sin duplicarse.
- Un cobro anulado no se borra y queda con su motivo.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| GET · POST | `/api/v1/tenants/{tenantId}/billing-concepts` | HU-04.01 |
| PATCH · DELETE | `/api/v1/tenants/{tenantId}/billing-concepts/{conceptId}` | HU-04.01 |
| GET · POST | `/api/v1/tenants/{tenantId}/enrollment-packages` | HU-04.02 |
| PATCH · DELETE | `/api/v1/tenants/{tenantId}/enrollment-packages/{packageId}` | HU-04.02 |
| POST | `/api/v1/tenants/{tenantId}/enrollments` | HU-04.03 |
| POST | `/api/v1/tenants/{tenantId}/charges` | HU-04.04 |
| POST | `/api/v1/tenants/{tenantId}/charges/{chargeId}/void` | HU-04.06 |
| (job) | Generación de mensualidades (Hangfire) | HU-04.05 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| HU-04.01 | Configurar conceptos de cobro | MVP | S | EP-01 | Pendiente |
| HU-04.02 | Crear paquetes de inscripción | MVP | S | HU-04.01 | Pendiente |
| HU-04.03 | Inscribir jugador con paquete o conceptos sueltos | MVP | M | HU-04.02, EP-02 | Pendiente |
| HU-04.04 | Agregar un cobro suelto | MVP | S | HU-04.01, EP-02 | Pendiente |
| HU-04.06 | Anular un cobro | MVP | S | HU-04.04 | Pendiente |
| HU-04.05 | Generar las mensualidades del periodo | MVP | M | HU-04.03 | Pendiente |
| HU-04.07 | Pausar o finalizar una inscripción | Post-MVP | S | HU-04.05 | Pendiente |
| HU-04.08 | Descuento por hermanos o beca | Post-MVP | S | HU-04.03 | Pendiente |

## HU-04.01 Configurar conceptos de cobro
MVP · S · Depende de: EP-01 · Pendiente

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
**Impacto en documentación:** catálogo de errores ([6.2](../conventions.md#62-api-rest)): `CONCEPT_CODE_TAKEN`, `CONCEPT_IN_USE`.

## HU-04.02 Crear paquetes de inscripción
MVP · S · Depende de: HU-04.01 · Pendiente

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

## HU-04.03 Inscribir jugador con paquete o conceptos sueltos
MVP · M · Depende de: HU-04.02, EP-02 · Pendiente

**Descripción:** como admin o staff, quiero inscribir a un jugador, para que se le generen sus cobros.

**Criterios de aceptación**
1. `[Int]` Dado un paquete, cuando inscribo, entonces los conceptos mensuales quedan como ítems recurrentes (con precio promocional, precio regular y último periodo de promoción) y los únicos como cobros PENDING inmediatos, a nombre del acudiente principal → 201.
2. `[Int]` Dado un concepto en $0, entonces su cobro queda PAID automáticamente.
3. `[Int]` Dada la inscripción, entonces el primer mes se cobra completo.
4. `[Int]` Dado un cambio posterior en el paquete, entonces la inscripción conserva los precios copiados.
5. `[Int]` Dados conceptos elegidos uno por uno (sin paquete), entonces se generan igual.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/enrollments` → 201
- Petición: `{ playerId, packageId? , items?: [{ conceptId, price? }], billingDay, startDate }`
- Respuesta: `{ id, status, recurringItems: [...], charges: [{ id, description, amount, dueDate, status }] }`
- Errores: 400 `VALIDATION_ERROR` · 404 · 409 `PLAYER_ALREADY_ENROLLED`

**Notas técnicas:** tablas `enrollments`, `enrollment_items`, `charges`. Con EP-09: 422 `PLAN_LIMIT_REACHED`.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../conventions.md#62-api-rest)): `PLAYER_ALREADY_ENROLLED`.

## HU-04.04 Agregar un cobro suelto
MVP · S · Depende de: HU-04.01, EP-02 · Pendiente

**Descripción:** como admin o staff, quiero cobrar un concepto fuera de la inscripción (uniforme, torneo), para registrar lo que el jugador debe.

**Criterios de aceptación**
1. `[Int]` Dado un jugador y un concepto, cuando creo el cobro, entonces queda PENDING con monto, vencimiento y el acudiente principal como responsable → 201.
2. `[Int]` Dado un monto vacío, entonces usa el precio de lista del concepto.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/charges` → 201
- Petición: `{ playerId, conceptId, amount?, dueDate, description? }`
- Respuesta: `{ id, description, amount, dueDate, status, responsibleGuardianId }`
- Errores: 400 `VALIDATION_ERROR` · 404

**Impacto en arquitectura:** —
**Impacto en documentación:** —

## HU-04.06 Anular un cobro
MVP · S · Depende de: HU-04.04 · Pendiente

**Descripción:** como owner o admin, quiero anular un cobro mal creado, para que deje de aparecer como deuda.

**Criterios de aceptación**
1. `[Int]` Dado un cobro sin abonos y un motivo, cuando lo anulo, entonces queda VOID con su motivo; no se borra.
2. `[Int]` Dado un cobro con abonos, entonces responde 409 `CHARGE_HAS_PAYMENTS`.
3. `[Int]` Dado un STAFF, entonces responde 403 `INSUFFICIENT_ROLE`.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/charges/{chargeId}/void` → 200
- Petición: `{ reason }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 409 `CHARGE_HAS_PAYMENTS`

**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../conventions.md#62-api-rest)): `CHARGE_HAS_PAYMENTS`.

## HU-04.05 Generar las mensualidades del periodo
MVP · M · Depende de: HU-04.03 · Pendiente

**Descripción:** como academia, quiero que las mensualidades se generen solas, para no crearlas a mano.

**Criterios de aceptación**
1. `[Int]` Dado un ítem recurrente activo, cuando corre el job del periodo, entonces se crea un cobro por ítem y periodo; si corre dos veces, no se duplica.
2. `[Int]` Dado un ítem con promoción, entonces hasta `promo_until_period` usa el precio promocional y después el regular.
3. `[Int]` Dadas dos academias, entonces el job procesa cada una con su tenant fijado y no mezcla datos.

**Contrato:** sin endpoint público. Job recurrente de Hangfire (dentro de la API); en Development, disparable desde el panel de Hangfire.
**Notas técnicas:** idempotencia por el único `(enrollment_item_id, period)`; responsable = acudiente principal al generar.
**Impacto en arquitectura:** primer job de Hangfire; define cómo un proceso sin usuario fija el tenant para RLS (decisión pendiente en la [sección 9](../open-questions.md)).
**Impacto en documentación:** ADR sobre la ejecución de jobs con RLS.

## HU-04.07 Pausar o finalizar una inscripción
Post-MVP · S · Depende de: HU-04.05 · Pendiente — *por refinar*

**Descripción:** como admin, quiero pausar o finalizar una inscripción, para que no se generen mensualidades mientras esté PAUSED o ENDED.

## HU-04.08 Descuento por hermanos o beca
Post-MVP · S · Depende de: HU-04.03 · Pendiente — *por refinar*

**Descripción:** como owner, quiero un precio especial en un ítem con motivo obligatorio, para manejar hermanos y becas.
