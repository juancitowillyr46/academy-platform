# EP-07 — Notificaciones

**Estado:** Pendiente · **Prioridad:** MVP (enlaces `wa.me`) · **Esfuerzo:** 1 S

**Descripción**
Recordar los pagos sin integraciones costosas.
- **Incluye:** recordatorio por WhatsApp con enlace `wa.me`.
- **No incluye:** lista diaria, recibo por correo (Post-MVP), API oficial de WhatsApp (Futuro).

**Criterios de aceptación**
- Desde el estado de cuenta de María se obtiene un enlace que abre WhatsApp con el detalle de lo pendiente.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| GET | `/api/v1/tenants/{tenantId}/guardians/{guardianId}/reminder` | HU-07.01 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| HU-07.01 | Generar recordatorio por WhatsApp | MVP | S | HU-05.03 | Pendiente |
| HU-07.02 | Lista diaria de recordatorios | Post-MVP | S | HU-07.01 | Pendiente |
| HU-07.03 | Recibo por correo | Post-MVP | M | EP-05 | Pendiente |
| HU-07.04 | API oficial de WhatsApp | Futuro | — | HU-07.01 | Pendiente |

## HU-07.01 Generar recordatorio por WhatsApp
MVP · S · Depende de: HU-05.03 · Pendiente

**Descripción:** como admin o staff, quiero un enlace que abra WhatsApp con el mensaje de cobro listo, para recordar los pagos rápido.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente con saldo, entonces devuelve el mensaje con el detalle de lo pendiente y el enlace `wa.me` a su celular.
2. `[Int]` Dado un acudiente sin celular, entonces responde 409 `GUARDIAN_WITHOUT_PHONE`.
3. `[Unit]` Dado un mensaje con tildes, saltos de línea y montos en pesos, entonces el enlace queda bien codificado.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/guardians/{guardianId}/reminder` → 200
- Respuesta: `{ phone, message, waUrl }`
- Errores: 404 · 409 `GUARDIAN_WITHOUT_PHONE`

**Notas técnicas:** destinatario: el acudiente consultado (normalmente el principal o el que tenga `receives_notifications`). Montos en COP con formato colombiano.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores ([6.2](../conventions.md#62-api-rest)): `GUARDIAN_WITHOUT_PHONE`.

## HU-07.02 Lista diaria de recordatorios
Post-MVP · S · Depende de: HU-07.01 · Pendiente — *por refinar*

**Descripción:** cobros por vencer y vencidos del día, cada uno con su enlace de WhatsApp.

## HU-07.03 Recibo por correo
Post-MVP · M · Depende de: EP-05 · Pendiente — *por refinar*

**Descripción:** al confirmar un pago, enviar el recibo por correo con la marca de la academia.

## HU-07.04 API oficial de WhatsApp
Futuro · — · Depende de: HU-07.01 · Pendiente — *por refinar*
