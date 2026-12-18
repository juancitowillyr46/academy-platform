# HU-02.08 Buscar y ver jugadores
MVP · S · Depende de: HU-02.01

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/players

**Descripción:** como miembro, quiero buscar un jugador y ver su ficha resumida, para encontrarlo rápido en la cancha.

**Criterios de aceptación**
1. `[Int]` Dada una búsqueda por parte del nombre (sin distinguir mayúsculas ni tildes) o por el documento completo, entonces devuelve la lista paginada. La pueden usar todos los miembros activos.
2. `[Int]` Dado un filtro por uno o varios estados, entonces solo devuelve jugadores en esos estados. Sin filtro, devuelve todos.
3. `[Int]` Dada la ficha de un jugador, entonces incluye sus acudientes (principal primero) y su saldo pendiente.
4. `[Int]` Dado un VIEWER, entonces ve la ficha sin documento ni celulares (llegan en `null`) y no encuentra jugadores por documento.
5. `[Int]` Dados jugadores de otra academia, entonces no aparecen en la lista y su ficha responde 404.
6. `[Int]` Dado un jugador que no existe, entonces responde 404 `RESOURCE_NOT_FOUND`.
7. `[Int]` Dada una búsqueda con `%`, `_` o `\`, entonces se buscan como texto normal.
8. `[Int]` Dadas las palabras en otro orden ("Pérez Juan"), entonces también lo encuentra.
9. `[Int]` Dada la lista, entonces sale por apellido y luego nombre, siempre en el mismo orden al pasar de página.
10. `[Int]` Dado un estado desconocido o una búsqueda de más de 100 caracteres o con caracteres de control, entonces responde 400 `VALIDATION_ERROR`.
11. `[Int]` Dada una persona que no es jugador, entonces no aparece en la lista y su ficha responde 404.
12. `[Int]` Dada una petición sin sesión, entonces responde 401.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/players?search=&status=&page=&pageSize=` (todos los roles) → 200, lista paginada `{ id, fullName, birthDate, status, primaryGuardianName }`
- `GET /api/v1/tenants/{tenantId}/players/{playerId}` (todos los roles) → 200 `{ id, fullName, birthDate, documentType, documentNumber, status, guardians: [{ id, fullName, phone, relationship, isPrimary }], balance: { pending, overdue } }`
- `status` admite varios, separados por coma
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 404 `RESOURCE_NOT_FOUND`

**Notas técnicas:** `balance` sale de `v_charge_balances` desde HU-05.02: `{ pending, pendingCount, overdue, overdueCount }`, `null` para VIEWER; antes devolvía 0. La API oculta documento y celulares al VIEWER; la base todavía le deja leer esas filas. Función `normalize_search`.
**Impacto en arquitectura:** —
**Impacto en documentación:** [4.4](../../security.md#44-protección-de-datos-colombia) (qué ve VIEWER); [5.4](../../data-model.md#54-diccionario-de-datos) (función `normalize_search`).
