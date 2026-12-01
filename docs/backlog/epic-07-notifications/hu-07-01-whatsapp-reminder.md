# HU-07.01 Generar recordatorio por WhatsApp
MVP · S · Depende de: HU-05.03

Épica: [EP-07](README.md) · Estado: ver la tabla de la épica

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
**Impacto en documentación:** catálogo de errores ([6.2](../../conventions.md#62-api-rest)): `GUARDIAN_WITHOUT_PHONE`.
