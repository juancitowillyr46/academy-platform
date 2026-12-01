# HU-02.04 Cambiar el acudiente principal
MVP · S · Depende de: HU-02.03

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

**Descripción:** como admin, quiero cambiar quién es el acudiente principal, para que los nuevos cobros salgan a su nombre.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente secundario, cuando lo marco como principal, entonces el anterior pasa a secundario en la misma operación (siempre hay un solo principal).
2. `[Int]` Dados cobros pendientes, entonces conservan su responsable anterior; los nuevos cobros usan el nuevo principal.

**Contrato**
- `PATCH /api/v1/tenants/{tenantId}/players/{playerId}/guardians/{guardianId}` → 200
- Petición: `{ isPrimary: true }` (también `relationship`, `receivesNotifications`)
- Errores: 404

**Impacto en arquitectura:** —
**Impacto en documentación:** —
