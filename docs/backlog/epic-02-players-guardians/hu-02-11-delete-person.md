# HU-02.11 Borrar un jugador o un acudiente
MVP · M · Depende de: HU-02.09

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/players

**Descripción:** como owner o admin, quiero borrar un jugador o un acudiente registrado por error, para que no aparezca en la academia.

**Criterios de aceptación**
1. `[Int]` Dado un jugador, cuando lo borro, entonces responde 204: sus vínculos con acudientes se quitan, deja de aparecer en la búsqueda y su ficha responde 404. Sus datos se conservan (borrado lógico).
2. `[Int]` Dado un jugador borrado, entonces se borra la persona completa con sus roles; cada acudiente que queda sin jugadores también se borra con su persona, salvo que sea jugador o tenga una autorización vigente (que dio o sobre él). Los vinculados a otro jugador se conservan.
3. `[Int]` Dado un jugador con una autorización vigente sobre él, entonces responde 409 `PLAYER_HAS_CONSENTS` y nada cambia. Las revocadas no lo impiden.
4. `[Int]` Dado un acudiente sin jugadores vinculados, cuando lo borro, entonces responde 204 y se borra la persona completa.
5. `[Int]` Dado un acudiente vinculado a algún jugador, entonces responde 409 `GUARDIAN_IN_USE`; dado uno con una autorización vigente que dio o sobre él, 409 `GUARDIAN_HAS_CONSENTS`. En los dos casos nada cambia.
6. `[Int]` Dado un jugador que también es acudiente de otro jugador, o un acudiente que también es jugador, entonces responde 409 `PERSON_HAS_OTHER_ROLE` y nada cambia: primero se quita el otro rol (HU-02.09).
7. `[Int]` Dado un STAFF o VIEWER, entonces responde 403 `INSUFFICIENT_ROLE` y la base también lo impide. OWNER y ADMIN pueden.
8. `[Int]` Dado un miembro, un jugador o un acudiente de otra academia, entonces responde 404 y nada cambia.
9. `[Int]` Dado un jugador o acudiente que no existe o ya está borrado, entonces responde 404 `RESOURCE_NOT_FOUND`.
10. `[Int]` Dada una persona borrada, entonces se puede registrar otra con el mismo documento (HU-02.01) → 201.
11. `[Int]` Dados borrar un jugador o un acudiente y vincularlos a la vez (HU-02.03), entonces no queda un vínculo con alguien borrado.
12. `[Int]` Dados borrar un jugador y registrar una autorización sobre él a la vez, entonces no queda una autorización vigente de un jugador borrado.
13. `[Int]` Dado un fallo al guardar, entonces nada cambia.
14. `[Int]` Dado un borrado, entonces `audit_logs` guarda quién y cuándo, sin datos personales.
15. `[Int]` Dado un jugador con algún pago, aunque esté revertido, entonces responde 409 `PLAYER_IN_USE` y nada cambia. Cuenta el pago que hizo (es su propio acudiente) y el que se aplicó a sus cobros (HU-00.13).

**Contrato**
- `DELETE /api/v1/tenants/{tenantId}/players/{playerId}` (OWNER, ADMIN) → 204
- `DELETE /api/v1/tenants/{tenantId}/guardians/{guardianId}` (OWNER, ADMIN) → 204
- Errores: 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 403 `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `PLAYER_HAS_CONSENTS` · 409 `PLAYER_IN_USE` · 409 `GUARDIAN_IN_USE` · 409 `GUARDIAN_HAS_CONSENTS` · 409 `PERSON_HAS_OTHER_ROLE`

**Notas técnicas:** un borrado siempre borra a la persona completa, nunca un solo rol (cada persona tiene un solo registro por rol, y uno borrado impediría volver a darle ese rol). un jugador que deja la academia no se borra: se cambia su estado (HU-02.12). Lo borrado no se recupera en el MVP; los datos quedan guardados. Con cobros no anulados no se borra (`PLAYER_IN_USE`, `GUARDIAN_IN_USE`, HU-04.03); con pagos, tampoco, aunque estén revertidos: el acudiente desde HU-05.01 y el jugador desde HU-00.13, porque el recibo muestra sus datos. Para revocar una autorización, HU-02.02; para quitar un acudiente, HU-02.09.
**Impacto en arquitectura:** OWNER y ADMIN pueden modificar `guardians` en la base (para el borrado lógico). Vincular un acudiente (HU-02.03) se protege contra el borrado simultáneo.
**Impacto en documentación:** [6.2](../../conventions.md#62-api-rest): los códigos `PLAYER_HAS_CONSENTS`, `GUARDIAN_IN_USE` y `PERSON_HAS_OTHER_ROLE`; [5.4](../../data-model.md), `guardians`: modifican OWNER y ADMIN.
