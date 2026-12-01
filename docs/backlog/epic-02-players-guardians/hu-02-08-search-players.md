# HU-02.08 Buscar y ver jugadores
MVP · S · Depende de: HU-02.01

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

**Descripción:** como miembro, quiero buscar un jugador y ver su ficha resumida, para encontrarlo rápido en la cancha.

**Criterios de aceptación**
1. `[Int]` Dada una búsqueda por nombre o documento (sin distinguir mayúsculas ni tildes), entonces devuelve la lista paginada.
2. `[Int]` Dado un filtro por estado, entonces solo devuelve jugadores en ese estado.
3. `[Int]` Dada la ficha de un jugador, entonces incluye sus acudientes (principal primero) y su saldo pendiente.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/players?search=&status=&page=&pageSize=` → 200, lista paginada `{ id, fullName, birthDate, status, primaryGuardianName }`
- `GET /api/v1/tenants/{tenantId}/players/{playerId}` → 200 `{ id, fullName, birthDate, documentType, documentNumber, status, guardians: [{ id, fullName, phone, relationship, isPrimary }], balance: { pending, overdue } }`
- Errores: 404

**Notas técnicas:** `balance` usa `v_charge_balances`; hasta EP-05 devuelve 0.
**Impacto en arquitectura:** —
**Impacto en documentación:** —
