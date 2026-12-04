# HU-02.09 Quitar un acudiente de un jugador
MVP · S · Depende de: HU-02.04

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/players, openspec/specs/audit-soft-delete

**Descripción:** como owner o admin, quiero quitar un acudiente vinculado por error, para que no figure en la ficha del jugador ni pueda autorizar o pagar por él.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente secundario, cuando lo quito, entonces el vínculo se borra → 204. La persona, su rol de acudiente y sus otros vínculos se conservan, y la ficha del jugador ya no lo muestra.
2. `[Int]` Dado el acudiente principal, entonces responde 409 `GUARDIAN_IS_PRIMARY` y nada cambia.
3. `[Int]` Dado un acudiente con una autorización vigente sobre ese jugador, entonces responde 409 `GUARDIAN_HAS_CONSENTS` y nada cambia. Las autorizaciones revocadas, o sobre otros jugadores, no lo impiden.
4. `[Int]` Dado un STAFF o VIEWER, entonces responde 403 `INSUFFICIENT_ROLE` y la base también lo impide. OWNER y ADMIN pueden.
5. `[Int]` Dado un miembro, un jugador o un acudiente de otra academia, entonces responde 404 y nada cambia.
6. `[Int]` Dado un jugador que no existe, o un acudiente que no está vinculado a él (también si ya se quitó), entonces responde 404 `RESOURCE_NOT_FOUND`.
7. `[Int]` Dados quitar un acudiente y hacerlo principal a la vez, entonces el jugador sigue con un solo principal.
8. `[Int]` Dados quitar un acudiente y registrar una autorización suya a la vez, entonces no queda una autorización vigente de alguien no vinculado.
9. `[Int]` Dado un vínculo quitado, entonces se puede volver a vincular a la misma persona (HU-02.03) → 201.
10. `[Int]` Dado un fallo al guardar, entonces el vínculo sigue igual.
11. `[Int]` Dado un vínculo quitado, entonces `audit_logs` guarda el autor, la fecha y la fila completa (los dos ids incluidos), sin datos personales.

**Contrato**
- `DELETE /api/v1/tenants/{tenantId}/players/{playerId}/guardians/{guardianId}` (OWNER, ADMIN) → 204
- Errores: 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `GUARDIAN_IS_PRIMARY` · 409 `GUARDIAN_HAS_CONSENTS`

**Notas técnicas:** el vínculo es una relación pura: se borra de verdad y queda en el historial (5.2). Para revocar una autorización, HU-02.02.
**Impacto en arquitectura:** `app_api` puede borrar solo en `guardian_links`.
**Impacto en documentación:** [6.2](../../conventions.md#62-api-rest): `DELETE` también en relaciones puras (borrado físico) y los códigos `GUARDIAN_IS_PRIMARY` y `GUARDIAN_HAS_CONSENTS`; la misma regla en `CLAUDE.md`; [5.2](../../data-model.md) y [5.4](../../data-model.md), `guardian_links`: OWNER y ADMIN borran.
